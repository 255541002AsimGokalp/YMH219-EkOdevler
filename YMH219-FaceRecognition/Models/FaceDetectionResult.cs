using OpenCvSharp;

namespace YMH219_FaceRecognition.Models;

public class FaceDetectionResult
{
    public Rect BoundingBox { get; init; }
    public string PredictedLabel { get; init; } = "Bilinmiyor";
    public double ConfidencePercent { get; init; }
}
