namespace Portsim.Fahrversuch;

public sealed class Ausweichen(Welt welt) : Verfahren(welt)
{
    public override string Name => "Ausweichen";
    public override bool Fahre(Fahrzeug f, Halteplatz ziel) => false;
    public override void Takt() { }
    public override bool Erscheine(Fahrzeug f) => true;
    public override void Verschwinde(Fahrzeug f) { }
    public override void Zustand(ref Pruefsumme p) { }
}
