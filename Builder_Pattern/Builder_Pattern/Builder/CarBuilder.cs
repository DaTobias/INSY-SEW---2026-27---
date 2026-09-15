using Builder_Pattern.models;

namespace Builder_Pattern.Builder;

// Builder
public class CarBuilder
{
    // 1. Private Felder für die Werte mit sinnvollen Standardwerten
    private string _color = "Weiß";
    private int _ps = 100;
    private bool _panorama = false;
    private bool _sitzheizung = false;

    // 2. Methoden zum Setzen der Werte (geben immer 'this' zurück)
    public CarBuilder WithColor(string color)
    {
        _color = color;
        return this;
    }

    public CarBuilder WithPS(int ps)
    {
        _ps = ps;
        return this;
    }

    public CarBuilder WithPanorama(bool enabled = true)
    {
        _panorama = enabled;
        return this;
    }

    public CarBuilder WithSitzheizung(bool enabled = true)
    {
        _sitzheizung = enabled;
        return this;
    }

    // 3. Die Build-Methode erzeugt das fertige Car-Objekt
    public Car Build()
    {
        // Optionale Validierung
        if (_ps <= 0)
        {
            throw new InvalidOperationException("PS muss größer als 0 sein.");
        }

        // Ruft den internal-Konstruktor deiner Car-Klasse auf
        return new Car(_color, _ps, _panorama, _sitzheizung);
    }
}