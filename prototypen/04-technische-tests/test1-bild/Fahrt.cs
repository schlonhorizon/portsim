using Godot;

/// <summary>Kamerafahrt von 60 Sekunden, in beiden Stufen gleich.</summary>
public static class Fahrt
{
    public const float Dauer = 60;
    public static readonly (string Name, float Von, float Bis)[] Abschnitte =
        { ("Uebersicht", 0, 13), ("Sinkflug", 13, 23), ("Boden", 23, 38), ("Schiff", 38, 51), ("Rueckflug", 51, 60) };

    // Zeit, Ort, Blickpunkt
    static readonly (float T, Vector3 P, Vector3 B)[] K =
    {
        (0,  new(-1500, 900, 1500),  new(0, 0, -300)),
        (5,  new(-500, 1000, 1700),  new(0, 0, -300)),
        (10, new(700, 850, 1100),    new(50, 0, -250)),
        (14, new(900, 520, 100),     new(150, 0, -250)),
        (18, new(620, 220, -560),    new(220, 0, -230)),
        (21, new(380, 60, -560),     new(300, 6, -330)),
        (23, new(300, 8, -470),      new(300, 4, -330)),
        (25, new(300, 3, -400),      new(300, 4, -290)),
        (28, new(300, 2.6f, -290),   new(299, 4, -215)),
        (29.5f, new(298, 2.6f, -256), new(255, 4, -243)),
        (30.5f, new(285, 2.6f, -250.5f), new(215, 4, -250.5f)),
        (33, new(180, 2.6f, -250.5f), new(100, 4, -250.5f)),
        (35.5f, new(40, 2.6f, -250.5f), new(-25, 4, -243)),
        (36.8f, new(4, 3, -243),     new(0, 5, -175)),
        (38, new(0, 4, -205),        new(0, 8, -120)),
        (40.5f, new(0, 10, -50),     new(10, 12, 40)),
        (42.5f, new(0, 14, 55),      new(60, 14, 75)),
        (44, new(30, 14, 100),       new(110, 14, 55)),
        (47, new(210, 16, 112),      new(290, 18, 45)),
        (50, new(400, 26, 125),      new(400, 20, 30)),
        (52.5f, new(470, 90, 260),   new(270, 10, 0)),
        (56, new(-100, 480, 900),    new(100, 0, -150)),
        (60, new(-1500, 900, 1500),  new(0, 0, -300)),
    };

    public static (Vector3 Ort, Vector3 Blick) Bei(float t)
    {
        t = Mathf.Clamp(t, 0, Dauer);
        int i = 0;
        while (i < K.Length - 2 && t > K[i + 1].T) i++;
        float h = K[i + 1].T - K[i].T, u = (t - K[i].T) / h;
        Vector3 Kurve(System.Func<int, Vector3> w)
        {
            Vector3 Steigung(int k)
            {
                if (k == 0 || k == K.Length - 1) return Vector3.Zero;
                float a = K[k].T - K[k - 1].T, b = K[k + 1].T - K[k].T;
                Vector3 da = (w(k) - w(k - 1)) / a, db = (w(k + 1) - w(k)) / b;
                Vector3 r = Vector3.Zero;
                for (int c = 0; c < 3; c++)       // ohne Überschwingen, sonst geht es durch Container
                    if (da[c] * db[c] > 0) r[c] = (a + b) / (b / da[c] + a / db[c]);
                return r;
            }
            float u2 = u * u, u3 = u2 * u;
            return (2 * u3 - 3 * u2 + 1) * w(i) + (u3 - 2 * u2 + u) * h * Steigung(i)
                 + (-2 * u3 + 3 * u2) * w(i + 1) + (u3 - u2) * h * Steigung(i + 1);
        }
        return (Kurve(k => K[k].P), Kurve(k => K[k].B));
    }
}
