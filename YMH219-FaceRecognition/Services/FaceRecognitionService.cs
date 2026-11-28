using OpenCvSharp;
using YMH219_FaceRecognition.Models;

namespace YMH219_FaceRecognition.Services;

public class FaceRecognitionService : IDisposable
{
    private readonly CascadeClassifier _cascade;
    private readonly string _datasetDir;
    private readonly List<(string Label, Mat FaceTemplate)> _samples = new();
    private static readonly OpenCvSharp.Size FaceSize = new(100, 100);

    public int SampleCount => _samples.Count;
    public int ClassCount => _samples.Select(s => s.Label).Distinct().Count();

    public FaceRecognitionService(string cascadePath, string datasetDir)
    {
        if (!File.Exists(cascadePath))
        {
            throw new FileNotFoundException(
               $"Yüz algılama model dosyası bulunamadı: {cascadePath}" + Environment.NewLine +

                "Lütfen haarcascade_frontalface_default.xml dosyasını Models klasörüne yerleştirin.",
                cascadePath);
        }

        _cascade = new CascadeClassifier(cascadePath);
        _datasetDir = datasetDir;
        Directory.CreateDirectory(_datasetDir);
        LoadDataset();
    }

    public void LoadDataset()
    {
        foreach (var (_, mat) in _samples) mat.Dispose();
        _samples.Clear();

        if (!Directory.Exists(_datasetDir)) return;

        foreach (var dir in Directory.GetDirectories(_datasetDir))
        {
            string label = Path.GetFileName(dir);
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                using var img = Cv2.ImRead(file, ImreadModes.Grayscale);
                if (img.Empty()) continue;

                var normalized = NormalizeFace(img);
                _samples.Add((label, normalized));
            }
        }
    }

    public List<FaceDetectionResult> DetectAndRecognize(Mat frame)
    {
        var results = new List<FaceDetectionResult>();
        using var gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        Rect[] faces = _cascade.DetectMultiScale(gray, 1.15, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(50, 50));

        foreach (var faceRect in faces)
        {
            using var faceRoi = new Mat(gray, faceRect);
            using var normalized = NormalizeFace(faceRoi);

            var (label, confidence) = Predict(normalized);
            results.Add(new FaceDetectionResult
            {
                BoundingBox = faceRect,
                PredictedLabel = label,
                ConfidencePercent = confidence
            });
        }

        return results;
    }

    public bool SaveFaceSample(Mat frame, string label)
    {
        using var gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        Rect[] faces = _cascade.DetectMultiScale(gray, 1.15, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(50, 50));
        if (faces.Length == 0) return false;

        // En büyük yüzü kaydet
        var largest = faces.OrderByDescending(f => f.Width * f.Height).First();
        using var roi = new Mat(gray, largest);
        using var normalized = NormalizeFace(roi);

        string safeLabel = string.Concat(label.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));
        if (string.IsNullOrWhiteSpace(safeLabel)) safeLabel = "Ornek";

        string labelDir = Path.Combine(_datasetDir, safeLabel);
        Directory.CreateDirectory(labelDir);
        string filePath = Path.Combine(labelDir, $"face_{DateTime.Now:yyyyMMdd_HHmmssfff}.png");
        Cv2.ImWrite(filePath, normalized);

        LoadDataset();
        return true;
    }

    private (string Label, double ConfidencePercent) Predict(Mat normalizedFace)
    {
        if (_samples.Count == 0)
            return ("Eğitim Verisi Yok", 0);

        string bestLabel = "Bilinmiyor";
        double bestScore = -1.0;

        foreach (var (label, sample) in _samples)
        {
            using var result = new Mat();
            Cv2.MatchTemplate(normalizedFace, sample, result, TemplateMatchModes.CCoeffNormed);
            Cv2.MinMaxLoc(result, out _, out double maxVal);
            if (maxVal > bestScore)
            {
                bestScore = maxVal;
                bestLabel = label;
            }
        }

        double percent = Math.Clamp((bestScore + 1.0) / 2.0 * 100.0, 0, 100);
        if (bestScore < 0.35)
            return ("Bilinmiyor", percent);

        return (bestLabel, percent);
    }

    private static Mat NormalizeFace(Mat grayFace)
    {
        var resized = new Mat();
        Cv2.Resize(grayFace, resized, FaceSize);
        Cv2.EqualizeHist(resized, resized);
        return resized;
    }

    public void Dispose()
    {
        _cascade.Dispose();
        foreach (var (_, mat) in _samples) mat.Dispose();
        _samples.Clear();
    }
}
