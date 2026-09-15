using Builder_Pattern.Builder;
using Builder_Pattern.models;

// 1. Sportwagen mit Extras
Car sportAuto = new CarBuilder()
    .WithColor("Schwarz")
    .WithPS(300)
    .WithPanorama()
    .WithSitzheizung()
    .Build();

sportAuto.Info();
// Ausgabe: Auto: Schwarz, 300 PS, Schiebedach: True, Sitzheizung: True


// 2. Einfaches Standardauto (nutzt Standardwerte: Weiß, 100 PS, keine Extras)
Car basisAuto = new CarBuilder()
    .WithColor("Rot")
    .Build();

basisAuto.Info();
// Ausgabe: Auto: Rot, 100 PS, Schiebedach: False, Sitzheizung: False