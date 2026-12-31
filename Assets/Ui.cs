using System;


using static Run;
partial class Game
{
    void IconArt(int id, int x, int y, int size)
    {
        var old = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(size, size);
        int original = id; if (id >= 13) id = Potion(id) ? 0 : new[] { 3, 5, 4, 7, 6, 10, 11, 3, 6, 10, 7, 8, 5, 11, 6, 3, 5, 7, 11, 5, 12, 10, 8, 7, 5, 3, 12, 11, 4, 7 }[id - 13];
        int a = original >= 13 ? hue[(original * 7) % 15] : new[] { red, mint, 0xc794ff, 0xb3dcff, red, 0x87acd9, gold, mint, red, gold, mint, red, 0xb998fc }[id], b = shade(a, 55);
        if (original == 19 || original == 40) { R(-6, -2, 13, 7, a); R(-6, 3, 13, 2, gold); for (int j = -5; j <= 5; j += 5) { D(j, -3, 2, white); D(j, 0, 1, ink); } }
        else if (id < 3)
        {
            R(-2, -6, 4, 5, white); R(-3, -7, 6, 2, 0xb57447); R(-4, -2, 8, 7, white); R(-5, -1, 10, 5, white); R(-3, 4, 6, 2, white);
            R(-3, -2, 6, 6, b); R(-4, 0, 8, 3, b); R(-2, 3, 4, 2, b); R(-3, 0, 6, 3, a); R(-2, -1, 2, 2, white); R(1, -3, 1, 1, a);
        }
        else if (id == 3 || id == 9) { for (int j = 0; j < 9; j++) { R(j - 4, 2 - j, 3, 3, a); R(j - 4, 2 - j, 1, 2, white); } R(-6, 4, 3, 3, b); for (int j = 0; j < 6; j++) R(-6 + j, j, 2, 2, gold); }
        else if (id == 4) { D(-3, -2, 4, a); D(3, -2, 4, a); D(0, 0, 7, a); R(-4, -4, 2, 2, white); R(-1, -6, 2, 2, ink); }
        else if (id == 5) { for (int i = -2; i <= 2; i += 2) { D(i, -i, 5, a); D(i, -i, 3, ink); R(i - 3, -i - 2, 2, 2, white); } }
        else if (id == 6 || id == 8) { for (int j = 0; j < 11; j++) R(-2 + j / 3, j - 5, 7 - j / 2, j < 3 ? 2 : 1, j < 3 ? a : white); R(-3, -5, 8, 2, b); }
        else if (id == 7) { D(0, 0, 7, white); R(-6, -2, 12, 4, white); D(0, 0, 5, a); R(-1, -3, 2, 6, ink); R(-2, -2, 2, 2, white); }
        else if (id == 10) { for (int j = -1; j <= 1; j++) { D(j * 4, -2 + Math.Abs(j) * 3, 3, a); R(j * 3, 0, 1, 5, b); } R(-3, 4, 7, 1, a); }
        else if (id == 11) { R(-4, -6, 2, 13, gold); R(-2, -5, 8, 6, a); D(-3, -6, 2, white); R(1, -4, 2, 4, gold); R(4, 1, 3, 2, b); }
        else { R(-5, -5, 6, 10, a); R(0, 1, 5, 4, a); R(-5, 4, 11, 2, b); R(-6, -6, 8, 2, gold); R(-2, -3, 3, 1, white); }
        g.Restore(old);
    }
    void Coin(int x, int y) { R(x - 10, y - 6, 20, 12, 0xba7338); R(x - 7, y - 9, 14, 18, gold); R(x - 4, y - 6, 8, 12, 0xdf9138); R(x - 2, y - 5, 4, 9, white); }
    void Stat(string label, string val, int x, int y, int w, int col)
    {
        T(label, x, y, w, 21, 13, dim); T(val, x, y + 19, w, 31, 22, col);
    }
    string MoveInfo(int h) => perks[h];
    int page,tab;
    void Offer(int j)
    {
        int i = j < 3 ? r.stock[j] : r.shelf[j - 3], x = 81 + j % 3 * 334, y = j < 3 ? 250 : 412;
        Box(x, y, 320, 150, line, 0x242036);
        if (i < 0) { D(x + 160, y + 49, 12, mint); T("EQUIPPED", x, y + 70, 320, 41, 19, mint); return; }
        int a = j < 3 ? colors[rarity[i]] : i >= 43 ? hue[(i * 7) % 15] : new[] { red, mint, 0xc794ff }[i];
        Box(x + 13, y + 13, 66, 66, line, j < 3 ? tints[rarity[i]] : ink); IconArt(i, x + 46, y + 47, 4);
        T(items[i], x + 88, y + 8, 229, 35, 21, a, false, true);
        T(effects[i], x + 88, y + 41, 225, 44, 16, white, false);
        int count = r.bag[i];
        T(j < 3 ? SetOf(i) >= 0 ? sets[SetOf(i)] : tiers[rarity[i]] : "PACK", x + 5, y + 93, 82, 18, 12, j < 3 ? colors[rarity[i]] : dim); T("×" + count, x + 15, y + 110, 66, 31, 21, white);
        bool on = r.gold >= price[i];
        bool hover = on && Link(x + 88, y + 94, 216, 43, () => { r.Buy(i); Save(); });
        Box(x + 88, y + 94, 216, 43, on ? gold : line, hover ? line : panel);
        T(on ? "BUY" : "NEED " + (price[i] - r.gold), x + 91, y + 96, 101, 39, 16, on ? white : dim); Coin(x + 212, y + 115); T(price[i].ToString(), x + 230, y + 94, 60, 42, 23, on ? gold : dim);
    }

    static string[] tiers = { "COMMON", "RARE", "EPIC", "GOD" };
    static int[] colors = { 0xc5cbd5, 0x72c6ff, 0xd7a0ff, 0xffda64 }, tints = { 0x535966, 0x215ca1, 0x7732a3, 0xe4a827 };
    bool chest, showOdds;
    int prize = -1;
    double spun;
    const double duration = 4.2;
    int[] reel = new int[27];
    void OpenChest()
    {
        chest = true; showOdds = false; prize = -1;
        for (int i = 0; i < reel.Length; i++) reel[i] = DrawItem(dice.Next(200));
    }
    void SpinChest()
    {
        if (showOdds || (prize >= 0 && t - spun < duration)) return;
        int reward = r.Spin(); if (reward < 0) return;
        if (prize >= 0) Array.Copy(reel, 20, reel, 0, 7);
        for (int i = 7; i < reel.Length; i++) reel[i] = DrawItem(dice.Next(200));
        reel[23] = prize = reward; Save(); reelIndex = 3; landed = false; spun = UnityEngine.Time.realtimeSinceStartupAsDouble;
    }
    string Rate(int k) { return (odds[k] / 2.0).ToString("0.0") + "%"; }
    void Chest()
    {
        buttons.Clear(); R(0, 66, 1152, 654, ink);
        if (showOdds) { OddsMenu(); return; }
        double p = prize < 0 ? 0 : Math.Max(0, Math.Min(1, (t - spun) / duration));
        bool spin = prize >= 0 && p < 1;
        double pos = 3 + 20 * (1 - Math.Pow(1 - p, 3) * (1 + 3 * p));
        ReelAudio(pos, spin);
        T("The Fortune Chest", 0, 89, 1152, 63, 42, gold, true, true);
        T("One spin awards one item. Gear equips automatically and stacks.", 0, 153, 1152, 32, 17, dim);
        R(0, 213, 1152, 278, panel);
        var state = g.Save(); g.SetClip(new UnityEngine.Rect(0, 215, 1152, 274));
        for (int j = 0; j < reel.Length; j++)
        {
            int x = 576 + (int)Math.Round((j - pos) * 218), i = reel[j], k = rarity[i];
            if (x < -105 || x > 1257) continue;
            Box(x - 102, 226, 204, 252, colors[k], tints[k]);
            R(x - 100, 228, 200, 35, shade(tints[k], 45));
            T(tiers[k], x - 100, 228, 200, 35, 15, white);
            IconArt(i, x, 325, 7);
            R(x - 100, 388, 200, 88, shade(tints[k], 33));
            T(items[i], x - 100, 391, 200, 40, 20, white, true, true);
            T(Rate(k), x - 100, 430, 200, 40, 25, colors[k]);
        }
        g.Restore(state);
        R(468, 218, 216, 4, gold); R(468, 482, 216, 4, gold); R(468, 218, 4, 268, gold); R(680, 218, 4, 268, gold);
        D(576, 215, 14, gold); D(576, 489, 14, gold);
        T(prize < 0 ? "The card under the gold marker wins." : spin ? "Rolling…" : items[prize] + " equipped   •   " + Detail(prize), 0, 518, 1152, 50, 22, prize < 0 || spin ? white : colors[rarity[prize]]);
        Btn("Back to shop", 68, 598, 260, 66, () => chest = false, Keys.Escape, false, !spin);
        Btn(spin ? "Spinning…" : r.gold < 22 ? "Need " + (22 - r.gold) + " more gold" : "Spin   /   22 gold", 352, 598, 448, 66, SpinChest, Keys.Enter, true, !spin && r.gold >= 22);
        Btn("View all odds", 824, 598, 260, 66, () => { page = 0; showOdds = true; }, Keys.O, false, !spin);
    }
    void OddsMenu()
    {
        T("Chest drop rates", 0, 91, 1152, 56, 36, gold, true, true);
        T("40 possible rewards   •   Each percentage is the chance of that item on one spin.", 0, 155, 1152, 34, 17, dim);
        for (int j = 0; j < 10; j++)
        {
            int i = 3 + page * 10 + j, x = 50 + j / 5 * 535, y = 222 + j % 5 * 70, k = rarity[i];
            Box(x, y, 517, 64, line, panel); R(x + 5, y + 5, 54, 54, tints[k]); IconArt(i, x + 32, y + 32, 3);
            T(items[i], x + 72, y + 5, 248, 27, 18, white, false); T(Detail(i), x + 72, y + 27, 265, 36, 14, dim, false);
            T(tiers[k], x + 324, y, 97, 64, 14, colors[k]); T(Rate(k), x + 420, y, 90, 64, 22, colors[k]);
        }
        Btn("‹", 158, 603, 62, 60, () => page = (page + 3) % 4, Keys.Left);
        T("Page " + (page + 1) + " / 4", 220, 603, 200, 60, 18);
        Btn("›", 420, 603, 62, 60, () => page = (page + 1) % 4, Keys.Right);
        Btn("Back to chest", 575, 603, 410, 60, () => showOdds = false, Keys.Escape, true);
    }
}






