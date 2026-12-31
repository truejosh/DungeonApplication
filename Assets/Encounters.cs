using System;
using System.Linq;

using static Run;
partial class Game
{
    void Proceed()
    {
        if (r.mode == 7) r.Next();
        result = false; strike = -5; Save();
    }
    void Interlude()
    {
        Box(80, 118, 992, 527);
        if (r.mode == 6)
        {
            T("Level " + r.rank + " reached", 86, 158, 980, 62, 40, gold, true, true);
            T("Choose one upgrade for the rest of this run.", 86, 225, 980, 42, 19);
            int[] icons = { 3, 5, 7, 6, 4, 24, 8, 19 };
            for (int j = 0; j < 3; j++)
            {
                int i = r.choices[j], x = 121 + j * 310;
                bool hover = Link(x, 301, 289, 242, () => { r.Upgrade(i); Play("land"); Proceed(); }, Keys.D1 + j);
                Box(x, 301, 289, 242, hover ? gold : line, hover ? 0x382847 : ink);
                IconArt(icons[i], x + 144, 361, 5);
                T(upgrades[i], x, 414, 289, 38, 25, gold, true, true); T(boosts[i], x, 459, 289, 34, 18);
                T("[" + (j + 1) + "]", x, 500, 289, 30, 15, dim);
            }
            T(r.xp + " / 100 XP toward the next level", 100, 574, 952, 36, 16, mint); return;
        }
        if (r.mode == 7)
        {
            T("A guardian approaches", 88, 157, 976, 65, 38, gold, true, true); Sprite(r.hero, 576, 453, 6);
            Btn("Fight", 392, 508, 368, 62, Proceed, Keys.Enter, true); return;
        }
        int n = r.room;
        string title = new[] { "", "Forgotten reliquary", "Moonwell", "The wandering smith", "The blood tithe" }[n];
        string text = new[] { "", items[r.loot] + "   •   " + Detail(r.loot), "Drink from the silver spring or keep a shard of its stone.", "The smith offers a tempered blade or a free " + items[r.loot] + ".", "The keeper trades gold for blood. A tonic is yours if you decline." }[n];
        string left = new[] { "", "Equip " + items[r.loot], "Restore 55 HP", "Pay 18 gold   /   +3 damage", "Lose 12 HP   /   +38 gold" }[n];
        string right = new[] { "", "Sell for 24 gold", "+15 HP and max HP", "Take " + items[r.loot], "Take Red tonic" }[n];
        T(title, 88, 152, 976, 62, 36, gold, true, true);
        if (n == 3) Sprite(3, 576, 382, 5); else IconArt(n == 1 ? r.loot : n == 2 ? 7 : 4, 576, 303, 9);
        T(text, 101, 399, 950, 57, 19);
        T(names[r.hero] + "   •   " + r.hp + " / " + r.max + " HP     •     Level " + r.rank, 90, 457, 970, 43, 17, mint);
        Btn(left, 146, 522, 414, 65, () => { r.TakeEvent(true); Proceed(); }, Keys.D1, true, (n != 3 || r.gold >= 18) && (n != 4 || r.hp > 12));
        Btn(right, 592, 522, 414, 65, () => { r.TakeEvent(false); Proceed(); }, Keys.D2);
    }
    int selectedSet;
    void SetsPage()
    {
        T("Collect any two different items in a set to unlock its bonus automatically. Duplicate copies count once.",70,190,1012,40,17,dim);
        for(int j=0;j<sets.Length;j++){
            int id=j,y=238+j*68;
            int owned=parts[j].Count(i=>r.bag[i]>0);
            bool active=r.linked[j],over=Link(78,y,326,62,()=>selectedSet=id);
            Box(78,y,326,62,j==selectedSet?gold:over?white:line,j==selectedSet?line:ink);
            T(sets[j],92,y+3,186,29,18,white,false);
            T(active?"ACTIVE":owned+" / 2",278,y+3,114,29,16,active?mint:dim);
            T(benefits[j],92,y+31,300,25,16,active?mint:gold,false);
        }
        int set=selectedSet,row=0;
        bool on=r.linked[set];
        T(sets[set]+"   •   "+(on?"Bonus active":"Collect "+(2-parts[set].Count(i=>r.bag[i]>0))+" more to unlock"),423,236,650,38,20,on?mint:gold);
        foreach(int i in parts[set].OrderByDescending(i=>r.bag[i]>0)){
            int y=280+row++*60;
            bool have=r.bag[i]>0;
            Box(423,y,650,56,have?mint:line,ink);
            R(430,y+6,44,44,tints[rarity[i]]);IconArt(i,452,y+28,2);
            T(items[i],488,y+3,404,25,17,white,false);
            T(Detail(i),488,y+26,463,27,15,dim,false);
            T(have?"Owned ×"+r.bag[i]:"Missing",950,y,115,56,16,have?mint:dim);
        }
        if(row<6)T("Find missing items in the shop or loot box.",423,286+row*60,650,42,16,dim);
    }
    void Trophies()
    {
        T("Permanent rewards apply from your next run.", 90, 150, 970, 51, 18, dim);
        for (int i = 0; i < 6; i++)
        {
            int y = 214 + i * 67; bool on = r != null && r.medals[i]; R(111, y, 930, 58, ink);
            D(139, y + 29, 10, on ? gold : line); T(badges[i], 165, y, 211, 58, 18, on ? gold : dim, false);
            T(tasks[i], 379, y, 329, 58, 16, white, false); T(gifts[i], 705, y, 323, 58, 16, on ? mint : dim);
        }
    }
}




