namespace Builder_Pattern.models;

// Car Klasse
public class Car
{
    public string Color { get; init; }
    public int PS { get; init; }
    public bool Panorama { get; init; }
    public bool Sitzheizung { get; init; }

    internal Car(string color, int ps, bool panorama, bool sitzheizung)
    {
        Color = color;
        PS = ps;
        Panorama = panorama;
        Sitzheizung = sitzheizung;
    }

    public void Info()
    {
        Console.WriteLine($"Auto: {Color}, {PS} PS, Schiebedach: {Panorama}, Sitzheizung: {Sitzheizung}");
    }
    
}