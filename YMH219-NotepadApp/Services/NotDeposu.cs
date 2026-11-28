using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

public class NotDeposu
{
    private readonly JsonSerializerOptions _jsonOptions;

    public string VarsayilanDosyaYolu { get; }

    public NotDeposu(string? dosyaYolu = null)
    {
        VarsayilanDosyaYolu = dosyaYolu ?? Path.Combine(AppContext.BaseDirectory, "notlar.json");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    public List<Not> Yukle(string? dosyaYolu = null)
    {
        string hedefYol = dosyaYolu ?? VarsayilanDosyaYolu;

        if (!File.Exists(hedefYol))
        {
            throw new FileNotFoundException("Not dosyası bulunamadı.", hedefYol);
        }

        try
        {
            using var reader = new StreamReader(hedefYol, Encoding.UTF8);
            string json = reader.ReadToEnd();

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Not>();
            }

            var notlar = JsonSerializer.Deserialize<List<Not>>(json, _jsonOptions);
            return notlar ?? new List<Not>();
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("JSON dosyası bozuk veya geçersiz biçimde.", ex);
        }
    }

    public void Kaydet(List<Not> notlar, string? dosyaYolu = null)
    {
        string hedefYol = dosyaYolu ?? VarsayilanDosyaYolu;
        string? klasor = Path.GetDirectoryName(hedefYol);

        if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        string json = JsonSerializer.Serialize(notlar, _jsonOptions);
        using var writer = new StreamWriter(hedefYol, false, Encoding.UTF8);
        writer.Write(json);
    }

    public void TxtDisaAktar(Not not, string dosyaYolu)
    {
        using var writer = new StreamWriter(dosyaYolu, false, Encoding.UTF8);
        writer.WriteLine($"Başlık: {not.Baslik}");
        writer.WriteLine($"Kategori: {not.Kategori}");
        writer.WriteLine($"Oluşturma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Düzenleme Tarihi: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine(new string('-', 50));
        writer.WriteLine(not.Icerik);
    }
}
