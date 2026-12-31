using System;
using System.IO;



// Arcade score with electric guitar. Sixteen steps per bar, eight bars per loop.
static class ArcadeMusic
{
    const int rate = 24000;
    public static byte[] Render(int track, int volume, bool guitarLead = true)
    {
        bool fight = track == 1, shop = track == 2;
        int step = fight ? 3750 : shop ? 5000 : 4500;
        int[] roots = fight ? new[] { 40, 36, 43, 38, 40, 41, 36, 35 } : shop ? new[] { 41, 45, 38, 43, 41, 40, 38, 36 } : new[] { 38, 34, 41, 36, 38, 34, 43, 33 };
        int[][] lead = fight ? new[]{
 new[]{0,7,12,10,7,-1,3,5},new[]{7,12,16,-1,14,12,7,4},new[]{12,7,9,4,7,2,-1,4},new[]{5,7,12,14,17,14,12,7},
 new[]{0,3,7,12,15,14,10,7},new[]{12,-1,7,4,9,7,4,2},new[]{4,7,11,12,16,14,12,9},new[]{7,8,4,7,12,-1,8,4}}
        : shop ? new[]{new[]{4,7,-1,9,12,9,7,-1},new[]{3,-1,7,10,12,-1,7,3},new[]{5,3,0,-1,7,10,9,7},new[]{4,-1,2,4,7,-1,-1,2},
 new[]{7,9,12,-1,16,14,12,9},new[]{7,-1,10,7,3,5,7,-1},new[]{12,9,5,3,7,-1,3,2},new[]{4,7,9,-1,7,4,2,-1}}
        : new[]{new[]{0,-1,7,3,10,7,-1,5},new[]{4,7,12,-1,9,7,4,-1},new[]{7,-1,12,9,7,4,2,4},new[]{5,4,2,-1,7,-1,-1,-1},
 new[]{12,10,7,5,3,-1,7,10},new[]{12,-1,16,14,12,7,-1,9},new[]{3,7,10,12,15,12,10,7},new[]{7,-1,4,5,7,10,12,-1}};
        int[] thirds = fight ? new[] { 3, 4, 4, 3, 3, 4, 4, 4 } : shop ? new[] { 4, 3, 3, 4, 4, 3, 3, 4 } : new[] { 3, 4, 4, 4, 3, 4, 3, 4 };
        double[] mix = new double[step * 128]; var noise = new Random(713);
        for (int n = 0; n < 128; n++)
        {
            int bar = n / 16, j = n % 16, root = roots[bar], start = n * step;
            if (j % 2 == 0)
            {
                int note = lead[bar][j / 2];
                if (note >= 0)
                {
                    if (!guitarLead) Tone(mix, start, step * 17 / 10, root + 24 + note, .17, 0);
                    Tone(mix, start + step * 3, step, root + 24 + note, guitarLead ? .044 : .028, 1);
                }
                if (fight || j % 4 == 0) Tone(mix, start, step * (fight ? 17 : 32) / 10, root + (j % 8 == 6 ? 7 : j % 8 == 2 && fight ? 12 : 0), .35, 2);
            }
            if (fight ? j % 2 == 1 : j % 4 == 3) Tone(mix, start, step * 4 / 5, root + 12 + (j % 4 == 1 ? thirds[bar] : j % 4 == 3 ? 7 : j % 4 == 0 ? 0 : 12), .063, 1);
            bool kick = j == 0 || j == 8 || (fight && (j == 11)), snare = j == 4 || j == 12;
            for (int i = 0; i < step; i++)
            {
                double sec = (double)i / rate;
                if (kick) mix[start + i] += .34 * Math.Sin(370 * sec + 11 * (1 - Math.Exp(-sec * 55))) * Math.Exp(-sec * 24);
                if (snare || j % 4 == 2) mix[start + i] += (noise.NextDouble() * 2 - 1) * (snare ? .14 : .047) * Math.Exp(-sec * (snare ? 33 : 105)) * (shop ? .54 : 1);
            }
        }
        Guitar(mix, step, roots, thirds, fight, shop, guitarLead, lead);
        byte[] data = new byte[mix.Length * 2]; for (int i = 0; i < mix.Length; i++)
        {
            int v = (int)(Math.Tanh(mix[i]) * volume * 42); data[2 * i] = (byte)v; data[2 * i + 1] = (byte)(v >> 8);
        }
        return data;
    }
    // Stagger the strings slightly, then run the combined pickup through a soft amp.
    static void Guitar(double[] mix, int step, int[] roots, int[] thirds, bool fight, bool shop, bool guitarLead, int[][] melody)
    {
        var strings = new double[mix.Length];
        var pick = new Random(415);
        for (int bar = 0; bar < 8; bar++)
        {
            int start = bar * 16 * step, root = roots[bar];
            if (guitarLead)
            {
                for (int i = 0; i < 8; i++)
                {
                    int note = melody[bar][i]; if (note < 0) continue;
                    int length = i < 7 && melody[bar][i + 1] < 0 ? step * 37 / 10 : step * 19 / 10;
                    Pluck(strings, start + i * 2 * step, length, root + 12 + note, .96, pick);
                }
            }
            else if (fight)
            {
                foreach (int beat in new[] { 0, 6, 8, 14 })
                {
                    bool muted = beat % 8 != 0;
                    int at = start + beat * step, length = muted ? step * 6 / 5 : step * 27 / 10;
                    int n = root + (root < 40 ? 12 : 0);
                    Pluck(strings, at, length, n, muted ? .6 : .92, pick);
                    Pluck(strings, at + 116, length, n + 7, muted ? .47 : .75, pick);
                    if (!muted) Pluck(strings, at + 214, length, n + 12, .5, pick);
                }
            }
            else
            {
                int[] notes = { root + 12, root + 19, root + 24 + thirds[bar], root + 24 };
                int[] pattern = shop ? new[] { 0, 2, 1, 3, 2 } : new[] { 0, 1, 2, 3, 1 };
                int[] offsets = shop ? new[] { 1, 3, 7, 10, 13 } : new[] { 0, 2, 5, 9, 12 };
                for (int k = 0; k < 5; k++)
                {
                    int at = start + offsets[k] * step + pick.Next(64);
                    Pluck(strings, at, Math.Min(7, 17 - offsets[k]) * step, notes[pattern[k]], k == 0 ? .95 : .75, pick);
                }
            }
        }
        double cabinet = 0;
        for (int i = 0; i < mix.Length; i++)
        {
            double v = strings[i];
            cabinet += .55 * (Math.Tanh(v * (fight ? 1.65 : 1.1)) - cabinet);
            double output = cabinet * (guitarLead ? .34 : fight ? .065 : .055);
            mix[i] += output;
            mix[(i + step * 3 + 43) % mix.Length] += output * (fight ? .075 : .19);
        }
    }
    static void Pluck(double[] strings, int start, int len, int note, double velocity, Random pick)
    {
        // Damped steel-string modes sampled at the pickup. Higher partials decay faster.
        double f = 440 * Math.Pow(2, (note - 69) / 12.0), point = .142 + .03 * pick.NextDouble();
        var signal = new double[len];
        for (int h = 1; h <= 18 && h * f < 7200; h++)
        {
            double w = 2 * Math.PI * h * f * (1 + .000017 * h * h) / rate;
            double decay = Math.Exp(-(1.55 + .148 * h * h) / rate);
            double gain = 1.58 * Math.Sin(Math.PI * h * point) * Math.Sin(Math.PI * h * .236) / h;
            double c = 2 * decay * Math.Cos(w), d = decay * decay, prev = 0, cur = gain * Math.Sin(w);
            for (int i = 0; i < len; i++)
            {
                signal[i] += cur;
                double next = c * cur - d * prev; prev = cur; cur = next;
            }
        }
        for (int i = 0; i < len; i++)
        {
            double envelope = Math.Min(1, i / 44.0) * Math.Min(1, (len - i) / (len * .24));
            double attack = i < 300 ? .11 * (pick.NextDouble() * 2 - 1) * (1 - i / 300.0) : 0;
            strings[(start + i) % strings.Length] += (signal[i] + attack) * envelope * velocity;
        }
    }
    static void Tone(double[] a, int start, int len, int note, double gain, int voice)
    {
        double f = 440 * Math.Pow(2, (note - 69) / 12.0) / rate;
        for (int i = 0; i < len; i++)
        {
            double phase = i * f % 1, env = Math.Min(1, i / 36.0) * Math.Min(1, (len - i) / 200.0) * (1 - .5 * i / len);
            double wave = voice == 2 ? 4 * Math.Abs(phase - .5) - 1 : voice == 0 ? (phase < .5 ? 1 : -1) : (phase < .25 ? 1 : -.333);
            a[(start + i) % a.Length] += wave * env * gain;
        }
    }
}
partial class Game{
    bool guitarLead = true; int volume = 50; bool effectsOn = true, motion = true, cast;
    string prefs { get { return Path.Combine(Path.GetDirectoryName(Run.path), "settings.txt"); } }
    void InitSettings()
    {
        try { var s = File.ReadAllLines(prefs); volume = Math.Max(0, Math.Min(100, int.Parse(s[0]))); effectsOn = s[1] == "1"; motion = s[2] == "1"; guitarLead = s.Length <= 3 || s[3] == "1"; } catch { }

    }
    void StoreSettings() { try { Directory.CreateDirectory(Path.GetDirectoryName(prefs)); File.WriteAllLines(prefs, new[] { volume.ToString(), effectsOn ? "1" : "0", motion ? "1" : "0", guitarLead ? "1" : "0" }); } catch { saveFailed = true; } }
    void Settings()
    {
        T("Arcade music", 140, 170, 420, 54, 23, white, false);
        Btn("−", 635, 170, 75, 54, () => { volume = Math.Max(0, volume - 25); StoreSettings(); });
        T(volume + "%", 710, 170, 206, 54, 24, mint); Btn("+", 916, 170, 75, 54, () => { volume = Math.Min(100, volume + 25); StoreSettings(); });
        T("Battle and chest effects", 140, 265, 470, 54, 23, white, false);
        Btn(effectsOn ? "On" : "Off", 635, 265, 356, 54, () => { effectsOn = !effectsOn; StoreSettings(); Play("tick"); });
        T("Combat animations", 140, 360, 470, 54, 23, white, false);
        Btn(motion ? "Full" : "Reduced", 635, 360, 356, 54, () => { motion = !motion; StoreSettings(); });
        T("All sound", 140, 455, 470, 54, 23, white, false); Btn(muted ? "Muted" : "On", 635, 455, 356, 54, ToggleSound, Keys.M);
        T("Lead instrument", 140, 550, 470, 54, 23, white, false);
        Btn(guitarLead ? "Electric guitar" : "Arcade synth", 635, 550, 356, 54, () => { guitarLead = !guitarLead; StoreSettings(); });
    }
}
