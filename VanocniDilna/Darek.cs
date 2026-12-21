namespace VanocniDilna;

public class Darek
{
    private string _nazevDarku;
    private double _cenaDarku;

    public string NazevDarku
    {
        get => _nazevDarku;
        set => _nazevDarku = value ?? throw new ArgumentNullException(nameof(value));
    }

    public double CenaDarku
    {
        get => _cenaDarku;
        set => _cenaDarku = value;
    }

    public Darek(string nazevDarku, double cenaDarku)
    {
        NazevDarku = nazevDarku;
        CenaDarku = cenaDarku;
    }
}