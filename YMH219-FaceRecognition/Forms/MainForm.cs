using OpenCvSharp;
using OpenCvSharp.Extensions;
using YMH219_FaceRecognition.Services;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
namespace YMH219_FaceRecognition.Forms;

public class MainForm : Form
{
    private FaceRecognitionService? _service;
    private VideoCapture? _capture;
    private Mat? _currentFrame;
    private readonly System.Windows.Forms.Timer _cameraTimer = new() { Interval = 45 };

    private readonly PictureBox _picPreview = new() { Location = new Point(14, 60), Size = new Size(640, 420), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Black };
    private readonly Button _btnStartCam = new() { Text = "Kamera Başlat", Location = new Point(14, 14), Size = new Size(125, 34), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly Button _btnStopCam = new() { Text = "Kamera Durdur", Location = new Point(148, 14), Size = new Size(125, 34), BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Enabled = false };
    private readonly Button _btnLoadImg = new() { Text = "Görüntü Seç", Location = new Point(282, 14), Size = new Size(120, 34), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly TextBox _txtLabel = new() { Location = new Point(420, 19), Width = 115, PlaceholderText = "Kişi etiketi..." };
    private readonly Button _btnAddSample = new() { Text = "Örnek Ekle", Location = new Point(542, 14), Size = new Size(112, 34), BackColor = Color.FromArgb(124, 58, 237), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly Label _lblInfo = new() { Location = new Point(14, 490), Size = new Size(640, 40), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Text = "Durum: Hazır | Veri Seti: 0 sınıf, 0 örnek" };

    public MainForm()
    {
        Text = "YMH 219 - OpenCV Yüz Algılama ve Tanıma";
        ClientSize = new Size(668, 540);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Controls.AddRange(new Control[]
        {
            _btnStartCam, _btnStopCam, _btnLoadImg, _txtLabel, _btnAddSample, _picPreview, _lblInfo
        });

        InitializeService();

        _btnStartCam.Click += BtnStartCam_Click;
        _btnStopCam.Click += (_, _) => StopCamera();
        _btnLoadImg.Click += BtnLoadImg_Click;
        _btnAddSample.Click += BtnAddSample_Click;
        _cameraTimer.Tick += CameraTimer_Tick;
        FormClosing += (_, _) =>
        {
            StopCamera();
            _currentFrame?.Dispose();
            _service?.Dispose();
        };
    }

    private void InitializeService()
    {
        try
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string cascadePath = Path.Combine(baseDir, "Models", "haarcascade_frontalface_default.xml");
            string datasetDir = Path.Combine(baseDir, "Dataset");
            _service = new FaceRecognitionService(cascadePath, datasetDir);
            UpdateStatus("Hazır");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Model Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _lblInfo.Text = "Hata: Yüz algılama model dosyası (haarcascade_frontalface_default.xml) eksik!";
        }
    }

    private void BtnStartCam_Click(object? sender, EventArgs e)
    {
        if (_service == null)
        {
            MessageBox.Show("Model dosyası yüklenemediği için kamera başlatılamıyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            _capture = new VideoCapture(0);
            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = null;
                MessageBox.Show("Kamera açılamadı. Bilgisayarınızda kamera bağlı olduğundan ve izin verildiğinden emin olun.", "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _cameraTimer.Start();
            _btnStartCam.Enabled = false;
            _btnStopCam.Enabled = true;
            UpdateStatus("Kamera aktif");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kamera başlatılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void StopCamera()
    {
        _cameraTimer.Stop();
        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
        _btnStartCam.Enabled = true;
        _btnStopCam.Enabled = false;
        UpdateStatus("Kamera durduruldu");
    }

    private void CameraTimer_Tick(object? sender, EventArgs e)
    {
        if (_capture == null || !_capture.IsOpened()) return;

        using var frame = new Mat();
        if (_capture.Read(frame) && !frame.Empty())
        {
            ProcessAndDisplayFrame(frame);
        }
    }

    private void BtnLoadImg_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        StopCamera();

        using var dlg = new OpenFileDialog
        {
            Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
            Title = "Yüz Tanıma İçin Görüntü Seçin"
        };

        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using var img = Cv2.ImRead(dlg.FileName);
                if (img.Empty())
                {
                    MessageBox.Show("Seçilen görüntü okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                ProcessAndDisplayFrame(img);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Görüntü işleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnAddSample_Click(object? sender, EventArgs e)
    {
        if (_service == null || _currentFrame == null || _currentFrame.Empty())
        {
            MessageBox.Show("Örnek eklemek için önce kamerayı açın veya bir görüntü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string label = _txtLabel.Text.Trim();
        if (string.IsNullOrWhiteSpace(label))
        {
            MessageBox.Show("Lütfen eklenecek yüz için bir etiket (isim) girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_service.SaveFaceSample(_currentFrame, label))
        {
            MessageBox.Show($"'{label}' etiketi için yüz örneği kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateStatus($"Örnek eklendi: {label}");
        }
        else
        {
            MessageBox.Show("Mevcut karede algılanan bir yüz bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ProcessAndDisplayFrame(Mat sourceFrame)
    {
        if (_service == null) return;

        _currentFrame?.Dispose();
        _currentFrame = sourceFrame.Clone();

        using var display = sourceFrame.Clone();
        var results = _service.DetectAndRecognize(display);

        foreach (var res in results)
        {
            Cv2.Rectangle(display, res.BoundingBox, Scalar.LimeGreen, 2);
            string text = $"{res.PredictedLabel} ({res.ConfidencePercent:F1}%)";
            Cv2.PutText(display, text, new OpenCvSharp.Point(res.BoundingBox.X, Math.Max(20, res.BoundingBox.Y - 8)),
                HersheyFonts.HersheySimplex, 0.65, Scalar.Yellow, 2);
        }

        var oldImg = _picPreview.Image;
        _picPreview.Image = BitmapConverter.ToBitmap(display);
        oldImg?.Dispose();

        string summary = results.Count == 0
            ? "Yüz algılanmadı"
            : string.Join(", ", results.Select(r => $"{r.PredictedLabel} ({r.ConfidencePercent:F1}%)"));
        UpdateStatus(summary);
    }

    private void UpdateStatus(string detail)
    {
        int classes = _service?.ClassCount ?? 0;
        int samples = _service?.SampleCount ?? 0;
        _lblInfo.Text = $"Sonuç: {detail} | Veri Seti: {classes} etiket, {samples} örnek";
    }
}
