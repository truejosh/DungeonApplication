using System;
using System.Linq;

using static Run;

partial class Game
{
    int screen, diff, entry;
    int total { get { return r == null ? 0 : r.total; } }
    int[] roster = { 0, 1, 2, 3, 4, 15, 16 };
    string[] unlocks = { "Iron bark   /   +1 armor", "Ranger   /   New hero", "Flint star   /   +7 signature damage", "Oracle   /   New hero", "Wisp jar   /   +1 starting energy" };
    int[] goals = { 3, 5, 10, 15, 25 };
    void MenuPage()
    {
        if (screen == 0)
        {
            T("D U S K V A U L T", 0, 39, 1152, 102, 66, gold, true, true);
            T("T H E    G U A R D I A N S", 0, 136, 1152, 38, 17);
            Sprite(active ? r.hero : 0, 235, 467, 6); Sprite(active && r.mode == 1 ? r.boss : 5, 918, 467, 7, true);
            Box(362, 203, 428, 411);
            Btn("Play   /   New run", 386, 228, 380, 59, () => { screen = 1; selected = 0; }, Keys.Enter, true);
            Btn(active ? "Continue   •   " + names[r.hero] + "   " + levels[r.difficulty] + "   " + r.progress : "Continue", 386, 300, 380, 55, () => menu = false, Keys.R, false, active);
            Btn("Bestiary", 386, 368, 380, 52, () => { screen = 2; entry = r == null ? 0 : Math.Max(0, Array.FindIndex(r.seen, v => v > 0)); }, Keys.B);
            Btn("Records & unlocks", 386, 433, 200, 52, () => screen = 3, Keys.U);
            Btn("Achievements", 596, 433, 170, 52, () => screen = 5, Keys.A); Btn("Settings", 386, 498, 183, 54, () => screen = 4, Keys.S);
            Btn("Quit", 583, 498, 183, 54, Close, Keys.Escape);
            T(total + " guardians slain   •   " + (r == null ? 0 : r.wins.Sum()) + " clears", 370, 558, 412, 43, 16, mint);
            R(0, 650, 1152, 70, ink); int n = Array.FindIndex(goals, i => total < i);
            T(n < 0 ? "All heroes and starting gear unlocked" : "Next unlock   •   " + unlocks[n] + "     " + total + " / " + goals[n], 0, 654, 1152, 51, 18, gold);
            return;
        }
        Btn("Back", 985, 13, 132, 39, () => screen = 0, Keys.Escape);
        if (screen == 1) { Choose(); return; }
        T(screen == 2 ? "Guardian bestiary" : screen == 3 ? "Records & unlocks" : screen == 5 ? "Achievements" : "Settings", 170, 29, 812, 82, 41, gold, true, true);
        Box(76, 130, 1000, 515);
        if (screen == 2)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                int j = i, x = 102 + i % 6 * 158 + (i>=12?79:0), y = 137 + i / 6 * 102;
                bool known = r != null && r.seen[i] > 0;
                bool hover = Link(x, y, 148, 98, () => entry = j);
                Box(x, y, 148, 98, i == entry ? gold : hover ? white : line, ink);
                if (known) Sprite(enemies[i], x + 74, y + 72, 2, true); else T("?", x, y, 148, 64, 42, line);
                T(known ? names[enemies[i]] : "Unknown", x, y + 69, 148, 26, 15, known ? hue[enemies[i]] : dim);
            }
            bool found = r != null && r.seen[entry] > 0;
            T(found ? names[enemies[entry]] + "   /   " + skills[enemies[entry]] : "Undiscovered guardian", 100, 438, 952, 52, 26, gold, true, true);
            T(found ? desc[enemies[entry]] : "Meet this guardian in battle to reveal its ability.", 105, 493, 942, 44, 19);
            if (found) T("Phase II   •   " + phases[entry], 90, 534, 970, 33, 16, red); T(found ? "Armor "+plating[enemies[entry]]+"   •   Magic resist "+resist[enemies[entry]]+"   •   "+(MagicBoss(enemies[entry])?"Magic":"Physical")+" attacks    /    "+r.kills[entry]+" wins" : "", 100, 575, 952, 41, 18, mint);
        }
        else if (screen == 3)
        {
            for (int i = 0; i < 3; i++)
            {
                int x = 108 + i * 316;
                Box(x, 156, 304, 115, line, ink);
                T(levels[i], x, 161, 304, 40, 22, gold, true, true);
                T((r == null ? 0 : r.runs[i]) + " runs   •   " + (r == null ? 0 : r.wins[i]) + " clears", x, 204, 304, 26, 16);
                T("Best   " + (r == null ? 0 : r.best[i]) + " defeated", x, 231, 304, 30, 16, mint);
            }
            T(total + " lifetime kills   •   Unlocked gear equips at the start of each run.", 95, 284, 962, 47, 18);
            for (int i = 0; i < 5; i++)
            {
                int y = 344 + 55 * i;
                R(118, y, 917, 49, ink); D(150, y + 24, 9, total >= goals[i] ? mint : line);
                T(unlocks[i], 180, y, 575, 49, 18, white, false);
                T(total >= goals[i] ? "Unlocked" : total + " / " + goals[i] + " kills", 791, y, 230, 49, 17, total >= goals[i] ? mint : dim);
            }
        }
        else if (screen == 5) Trophies(); else Settings();
    }
    void Choose()
    {
        T("Choose your hero", 170, 16, 812, 64, 39, gold, true, true);
        for (int i = 0; i < 3; i++) { int j = i; Btn(levels[i], 218 + i * 242, 92, 232, 48, () => diff = j, Keys.None, i == diff); }
        T(diff == 0 ? "At full energy, bosses guard against a fourth consecutive Strike." : "Guardians gain " + (4 * diff) + "% health and " + (5 * diff) + " damage", 0, 144, 1152, 39, 16, white);
        for (int i = 0; i < 7; i++)
        {
            int k = roster[i], x = 26 + i * 158, y = k == selected ? 192 : 204, col = hue[k], needed = k == 15 ? 5 : k == 16 ? 15 : 0;
            bool locked = total < needed;
            bool over = !locked && Link(x, y, 151, 314, () => selected = k, Keys.D1 + i);
            Box(x, y, 151, 314, k == selected ? gold : over ? white : line, panel);
            R(x + 5, y + 5, 141, 143, shade(col, 22)); D(x + 75, y + 75, 67, shade(col, 33));
            Sprite(k, x + 75, y + 133, 3);
            T(names[k], x, y + 153, 151, 41, 23, white, true, true);
            T(life[k] + " HP", x, y + 195, 151, 26, 17, mint);
            T((power[k] - spread[k]+(k==15?4:0)) + "–" + (power[k] + spread[k]+(k==15?4:0)) + "  /  " + aim[k] + "%", x, y + 222, 151, 28, 17);
            T(roles[k],x,y+250,151,28,15,dim);T(locked ? needed + " kills to unlock" : skills[k], x, y + 278, 151, 27, 15, locked ? dim : col);
        }
        Box(35, 531, 1082, 135);
        T(names[selected] + "   /   " + skills[selected], 60, 533, 685, 32, 21, hue[selected], true, true);
        T(desc[selected], 60, 564, 680, 27, 16, white, true);
        T(Technique(selected)+"   •   3 energy   /   "+TechniqueInfo(selected),48,593,722,31,16,mint);
        T(moves[selected] + "   •   6 energy   /   " + MoveInfo(selected), 60, 624, 700, 32, 16, gold, true);
        Btn("Enter   •   " + levels[diff], 781, 565, 308, 67, () => { if (active) confirm = true; else BeginRun(); }, Keys.Enter, true);
        R(0, 678, 1152, 42, ink); T("1 – 7   Select hero     /     Damage range and hit chance shown below HP     /     Enter   Start", 0, 680, 1152, 36, 15, dim);
    }
}


















