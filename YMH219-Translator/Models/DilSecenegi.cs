namespace YMH219_Translator.Models;

public class DilSecenegi
{
    public string Kod { get; }
    public string Ad { get; }

    public DilSecenegi(string kod, string ad)
    {
        Kod = kod;
        Ad = ad;
    }

    public override string ToString() => $"{Ad} ({Kod.ToUpperInvariant()})";
}
