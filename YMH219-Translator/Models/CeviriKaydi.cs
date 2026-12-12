namespace YMH219_Translator.Models;

public class CeviriKaydi
{
    public string KaynakDil { get; set; } = string.Empty;
    public string HedefDil { get; set; } = string.Empty;
    public string KaynakMetin { get; set; } = string.Empty;
    public string CevrilenMetin { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Now;

    public override string ToString()
    {
        string kisaltilmis = KaynakMetin.Length > 28
            ? KaynakMetin.Substring(0, 28) + "..."
            : KaynakMetin;
        return $"[{Tarih:HH:mm}] {KaynakDil.ToUpperInvariant()} -> {HedefDil.ToUpperInvariant()}: {kisaltilmis}";
    }
}
