using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services;

public class CeviriServisi : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly string _gecmisDosyaYolu;

    public CeviriServisi(string? gecmisDosyaYolu = null)
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");

        _gecmisDosyaYolu = gecmisDosyaYolu ?? Path.Combine(AppContext.BaseDirectory, "ceviri_gecmisi.json");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    public static List<DilSecenegi> VarsayilanDilleriGetir()
    {
        return new List<DilSecenegi>
        {
            new("tr", "Türkçe"),
            new("en", "İngilizce"),
            new("de", "Almanca"),
            new("fr", "Fransızca"),
            new("es", "İspanyolca"),
            new("it", "İtalyanca"),
            new("ru", "Rusça"),
            new("ar", "Arapça"),
            new("ja", "Japonca"),
            new("ko", "Korece")
        };
    }

    public async Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new ArgumentException("Çevrilecek metin boş olamaz.", nameof(metin));
        }

        if (string.Equals(kaynakDilKodu, hedefDilKodu, StringComparison.OrdinalIgnoreCase))
        {
            return metin;
        }

        string encodedText = Uri.EscapeDataString(metin.Trim());
        string langPair = Uri.EscapeDataString($"{kaynakDilKodu}|{hedefDilKodu}");
        string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={langPair}";

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(url, cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("Çeviri servisi zaman aşımına uğradı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Çeviri servisine ulaşılamadı. İnternet bağlantınız kesik olabilir.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Çeviri servisi hata döndürdü (HTTP {(int)response.StatusCode}).");
        }

        string json = await response.Content.ReadAsStringAsync(cancellationToken);

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("responseStatus", out var statusProp))
            {
                string statusStr = statusProp.ToString();
                if (statusStr != "200")
                {
                    string detay = root.TryGetProperty("responseDetails", out var detailProp)
                        ? detailProp.GetString() ?? "Bilinmeyen servis hatası."
                        : "Servis isteği reddetti.";
                    throw new InvalidOperationException($"API Hatası ({statusStr}): {detay}");
                }
            }

            if (root.TryGetProperty("responseData", out var dataProp) &&
                dataProp.TryGetProperty("translatedText", out var translatedProp))
            {
                string? sonuc = translatedProp.GetString();
                if (!string.IsNullOrWhiteSpace(sonuc))
                {
                    return WebUtility.HtmlDecode(sonuc);
                }
            }

            throw new InvalidDataException("API yanıtında çeviri metni bulunamadı.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Sunucudan gelen JSON yanıtı çözümlenemedi.", ex);
        }
    }

    public List<CeviriKaydi> GecmisiYukle()
    {
        if (!File.Exists(_gecmisDosyaYolu))
        {
            return new List<CeviriKaydi>();
        }

        try
        {
            string json = File.ReadAllText(_gecmisDosyaYolu, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<CeviriKaydi>();
            }

            return JsonSerializer.Deserialize<List<CeviriKaydi>>(json, _jsonOptions) ?? new List<CeviriKaydi>();
        }
        catch
        {
            return new List<CeviriKaydi>();
        }
    }

    public void GecmisiKaydet(List<CeviriKaydi> gecmis, string? ozelDosyaYolu = null)
    {
        string hedefYol = ozelDosyaYolu ?? _gecmisDosyaYolu;
        string json = JsonSerializer.Serialize(gecmis, _jsonOptions);
        File.WriteAllText(hedefYol, json, Encoding.UTF8);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
