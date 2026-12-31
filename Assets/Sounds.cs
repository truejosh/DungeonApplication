using System;
using System.IO;
using System.Collections.Generic;



partial class Game
{
    bool muted;
    int reelIndex;
    bool landed;
    static readonly string muteFile = Path.Combine(Path.GetDirectoryName(Run.path), "muted");
    void ToggleSound()
    {
        muted = !muted;
        if (muted) fx.Stop(); else Play("tick");
        try { Directory.CreateDirectory(Path.GetDirectoryName(muteFile)); if (muted) File.WriteAllText(muteFile, ""); else File.Delete(muteFile); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
    void AudioButton()
    {
        if(!menu&&r.mode==1&&!result&&!chest){Btn(muted?"Muted":"Sound",26,13,94,39,ToggleSound,Keys.M);return;}
        Btn(muted ? "Muted  [M]" : "Sound  [M]", menu ? 24 : 235, 13, 139, 39, ToggleSound, Keys.M);
    }
    void ReelAudio(double pos, bool moving)
    {
        if (prize < 0 || landed) return;
        int current = (int)Math.Floor(pos + 0.5);
        if (current > reelIndex) { reelIndex = current; Play("tick"); }
        if (!moving) { landed = true; Play(Run.rarity[prize] == 3 ? "god" : "land"); }
    }
}


