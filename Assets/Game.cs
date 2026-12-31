using System;
using System.IO;



using System.Collections.Generic;
using System.Linq;

using static Run;

public partial class Game : UnityEngine.MonoBehaviour
{
    Run r;
    int selected = 0; bool result; bool menu = true, confirm, gear, saveFailed;
    double strike = -5; int who; string splash = "";
    const int panel = 0x191729, line = 0x4c4057;
    void Box(int x, int y, int w, int h, int edge = line, int fill = panel) { R(x, y, w, h, edge); R(x + 2, y + 2, w - 4, h - 4, fill); }
    void Btn(string label, int x, int y, int w, int h, Action f, Keys k = Keys.None, bool main = false, bool on = true)
    {
        bool hover = on && Link(x, y, w, h, f, k);
        Box(x, y, w, h, !on ? 0x363143 : hover ? white : main ? gold : 0x75617a, !on ? 0x201d30 : main ? (hover ? white : gold) : hover ? 0x443450 : 0x2b253d);
        T(label, x, y, w, h, 16, !on ? 0x827a90 : main ? ink : white);
    }
    void Save() { try { r.Save(); saveFailed = false; } catch { saveFailed = true; } }
    bool active { get { return r != null && r.mode != 3 && !r.retired; } }
    void BeginRun() { r = new Run(selected, diff, r); menu = confirm = false; strike = -5; Save(); }
    void Draw(){
        Scene();
        UpdateMusic(); if (result) { if (r.mode != 3 && t - strike < 1.15 && motion) DeathScene(); else Result(); AudioButton(); return; }
        if (menu) MenuPage();
        else
        {
            R(0, 0, 1152, 66, ink); R(0, 65, 1152, 1, line);
            if(r.mode!=1)T("DUSKVAULT", 32, 0, 215, 64, 25, gold, false, true);
            if (r.endless) T("ENDLESS   •   " + r.level + " defeated", 390, 0, 360, 64, 20, gold); else for (int i = 0; i < r.limit; i++) { D(576 - (r.limit-1)*10 + 20*i, 33, 8, i < r.level ? mint : i == r.level ? gold : line); D(576 - (r.limit-1)*10 + 20*i, 33, 4, i < r.level ? mint : ink); }
            Coin(780, 32); T(r.gold.ToString(), 792, 0, 72, 64, 21, gold);
            Btn("Inventory", 868, 13, 129, 39, () => { gear = true; offset = tab = 0; }, Keys.I);if(r.mode==1)Btn("Combat log", 138,13,145,39,()=>journal=true,Keys.L);
            Btn("Menu", 1009, 13, 111, 39, () => { screen = 0; menu = true; selected = r.hero; }, Keys.Escape);
            if (r.mode == 1) Battle(); else if (r.mode == 2) Shop(); else if (r.mode >= 5) Interlude(); else End();
        }
        if(journal||intel){Info();return;}if (gear || confirm) Overlay(); if (chest) Chest(); if (!gear && !confirm) AudioButton();
        if (saveFailed) { R(0, 690, 1152, 30, ink); T("Could not save locally", 0, 690, 1152, 30, 16, red); }
    }
    void Swing(bool heavy, bool special = false)
    {
        int previous = r.turn; who = r.boss; r.Attack(heavy, special); if (previous == r.turn) return; moveId=special?2:heavy?1:0; cast = special || (r.hero == 1 && r.hit && r.hits % 3 == 0); Play(!r.hit ? (r.last == 0 ? "block" : "hurt") : special ? "skill" : heavy ? "heavy" : "hit"); result = r.mode != 1; strike = t; splash = r.last == 0 ? "BLOCK" : "-" + r.last; Save();
    }
    void Shop()
    {
        Box(50, 92, 1052, 592);
        T(names[r.order[(r.level - 1) % r.limit]] + " defeated    /    +" + r.paid + " gold    /    Rested for up to " + r.rest + " HP", 60, 103, 1032, 38, 18, mint);
        T("The Lantern Market", 60, 143, 1032, 58, 38, gold, true, true);
        T(names[r.hero] + "     " + r.hp + "/" + r.max + " HP      •      Gear stacks for this run. Potions go into your pack.", 60, 202, 1032, 34, 16, dim);
        for (int j = 0; j < 6; j++) Offer(j);
        Btn(r.rolled ? "Refreshed" : "Refresh shop  /  5 gold", 81, 595, 262, 57, () => { r.gold -= 5; r.rolled = true; r.Stock(); Save(); }, Keys.None, false, !r.rolled && r.gold >= 5);
        Btn("Loot chest   /   22 gold", 366, 595, 356, 57, OpenChest, Keys.L);
        T(r.linked.Count(v => v) + " active sets   •   Inventory for details", 749, 651, 320, 31, 14, mint);
        Btn("Descend   →", 749, 595, 320, 57, () => { r.Next(); strike = -5; Save(); }, Keys.Enter, true);
    }
    void Result()
    {
        bool won = r.mode != 3;
        Box(263, 95, 626, 545); T(won ? "Guardian slain" : "Defeated", 270, 115, 612, 66, 39, won ? gold : red, true, true);
        Sprite(won ? r.hero : who, 576, 370, 5);
        T(names[who] + "    /    " + r.turn + " turns", 272, 376, 608, 45, 22, hue[who]);
        T(r.log[0], 271, 431, 610, 45, 19, white);
        if (won && goals.Contains(total)) T("Unlocked   •   " + unlocks[Array.IndexOf(goals, total)], 270, 518, 612, 29, 15, gold); T(won ? "+" + r.paid + " GOLD   •   +" + r.bonusXP + " XP   •   " + r.progress : r.progress + " defeated", 272, 483, 608, 42, 19, mint);
        Btn(r.mode == 3 || r.mode == 4 ? "Run summary" : "Continue   →", 409, 550, 334, 57, Proceed, Keys.Enter, true);
    }
    void End()
    {
        bool win = r.mode == 4; Box(256, 113, 640, 535);
        T(win ? "Vault conquered" : "Fallen in battle", 260, 148, 632, 64, 42, gold, true, true);
        Sprite(win ? r.hero : r.boss, 576, 408, 5);
        T(win ? "All guardians have fallen." : names[r.boss] + " ended your run.", 260, 428, 632, 40, 21);
        T(names[r.hero] + "    /    " + r.progress + " defeated    /    " + r.gold + " gold", 260, 475, 632, 42, 18, dim);
        if (win) Btn("Continue endless", 291, 549, 277, 59, () => { r.ContinueEndless(); Proceed(); }, Keys.Enter, true);
        Btn(win ? "Finish run" : "Main menu", win ? 584 : 400, 549, win ? 277 : 352, 59, () => { if (win) { r.retired = true; Save(); } screen = 0; menu = true; selected = r.hero; }, win ? Keys.F : Keys.Enter, !win);
    }
    int offset;
    void Overlay()
    {
        buttons.Clear(); Fill(new UnityEngine.Rect(0,0,1152,720),new UnityEngine.Color(0,0,0,.77f));
        if (confirm)
        {
            Box(300, 250, 552, 200); T("Replace your saved run?", 300, 268, 552, 65, 26, gold, true, true);
            Btn("Cancel", 328, 358, 230, 54, () => confirm = false, Keys.Escape); Btn("Replace", 588, 358, 235, 54, BeginRun, Keys.Enter, true); return;
        }
        Box(53, 61, 1046, 602);
        T(names[r.hero] + "   •   " + r.hp + "/" + r.max + " HP     /     " + (r.minDamage+(r.hero==15?4:0))+"–"+(r.maxDamage+(r.hero==15?4:0)) + " strike" + "     /     " + r.Armor + " armor  /  "+r.MR+" magic resist     /     " + r.baseChance + "% hit     /     " + r.crit + "% crit", 80, 76, 992, 43, 20, mint);
        Btn("Equipment", 164, 135, 199, 47, () => tab = offset = 0, Keys.G, tab == 0);
        Btn("Potions", 379, 135, 184, 47, () => tab = 1, Keys.P, tab == 1);
        Btn("Close", 778, 135, 193, 47, () => gear = false, Keys.Escape);
        Btn("Set bonuses", 578, 135, 184, 47, () => tab = 2, Keys.T, tab == 2); if (tab == 2) { SetsPage(); return; }
        int[] list = tab == 1 ? bottles : Enumerable.Range(3, 40).Where(i => r.bag[i] > 0).ToArray();
        if (list.Length > 10) { Btn("‹", 74, 135, 76, 47, () => offset -= 10, Keys.Left, false, offset > 0); Btn("›", 999, 135, 76, 47, () => offset += 10, Keys.Right, false, offset + 10 < list.Length); list = list.Skip(offset).Take(10).ToArray(); }
        if (list.Length == 0) T("Win a battle to visit the market.", 100, 315, 952, 52, 20, dim);
        for (int j = 0; j < list.Length; j++)
        {
            int i = list[j], x = 80 + j / 5 * 502, y = 202 + j % 5 * 75;
            bool use = tab == 1 && r.Can(i);
            bool over = use && Link(x, y, 489, 68, () => { r.Drink(i); Save(); gear = false; });
            Box(x, y, 489, 68, over ? gold : line, over ? line : panel);
            R(x + 7, y + 7, 54, 54, tab == 1 ? ink : tints[rarity[i]]); IconArt(i, x + 34, y + 34, 3);
            T(items[i] + "   ×" + r.bag[i], x + 73, y + 4, 305, 30, 18, tab == 1 ? white : colors[rarity[i]], false);
            T(Detail(i)+(i==40&&r.crownSpent?"   (used)":""), x + 73, y + 27, 305, 39, 14, dim, false);
            T(tab == 0 ? tiers[rarity[i]] : use ? "DRINK" : r.bag[i] == 0 ? "EMPTY" : "—", x + 373, y, 109, 68, 16, use ? mint : dim);
        }
        T(tab == 0 ? "Armor pen "+r.ArmorPen+"    •    Magic pen "+r.MagicPen+"    •    " + r.drain + " HP per hit   •   +" + r.focus + " signature damage" : r.mode == 1 ? "Click a potion to use it for free. Buffs last for this fight." : "Potions can be used in battle.", 66, 582, 1020, 53, 17, gold);
    }

    void Effects(double dt)
    {
        if (!motion || !r.hit || dt > .85) return;
        if(Ranged(r.hero)){
            Projectile(dt);
            dt-=.27;
            if(dt<0)return;
        }
        if(moveId==2)Finisher(dt);
        if (r.critical || cast)
        {
            int col = r.critical ? gold : hue[r.hero];
            for (int i = 0; i < 17; i++)
            {
                double a = i * 2.4, d = dt * 245 * (1 + i % 4 * .24);
                D(776 + (int)(Math.Cos(a) * d), 335 + (int)(Math.Sin(a) * d + dt * dt * 98), Math.Max(1, 10 - (int)(dt * 12)), i % 3 == 0 ? white : col);
            }
            if (r.critical) T("CRIT  " + splash, 606, 228 - (int)(dt * 37), 340, 65, 34, gold);
        }
    }
    void DeathScene()
    {
        double dt = t - strike; Sprite(r.hero, 376, 462, 8);
        var saved = g.Save(); int cut = (int)(Math.Max(0, dt - .32) * 335);
        g.SetClip(new UnityEngine.Rect(564, 160 + cut, 440, Math.Max(1, 304 - cut)));
        Sprite(who, 776 + (int)(Math.Sin(dt * 64) * 8), 462, 8, true); g.Restore(saved);
        Effects(dt);
        var random = new Random(who);
        for (int i = 0; i < 160; i++)
        {
            int x = random.Next(676, 877), y = random.Next(191, 457); double age = dt - .32 - (y - 160) / 335.0;
            int vx = random.Next(-190, 190), vy = random.Next(100, 330);
            if (age > 0 && age < .72) R((int)(x + age * vx), (int)(y - age * vy + age * age * 160), 7, 7, i % 3 == 0 ? gold : hue[who]);
        }
        T(names[who] + " falls", 0, 509, 1152, 75, 39, gold, true, true);
    }
}














