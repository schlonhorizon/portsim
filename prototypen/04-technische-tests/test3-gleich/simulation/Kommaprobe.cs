#if KOMMAPROBE
// Nur für die Gegenprobe: Mit -p:Kommaprobe=ja muss der Bau scheitern.
namespace Portsim.Test2;
static class Kommaprobe { public static int Bremsweg(int v) => (int)(v * 0.5 + 1); }
#endif
