using System;
using System.Linq;
public partial class Run
{
    public static string[] phases ={
 "Each miss heals it for 4 more HP.","Powder kegs explode every second miss.",
 "Thorns reflect 5 instead of 3.","Siphon heals for all damage dealt.",
 "Strikes gain 5 damage.","Every hit triggers the veil.",
 "A miss also burns you for two turns.","Double strikes every third miss.",
 "Poison lasts four turns.","Your hit chance drops by 8 points.",
 "Every unblocked strike drains 2 energy.","Allure now cuts accuracy by 25 points.","Acid now adds 3 per strike, up to 15.","Execution now triggers below 50% HP.","The hunt deals and heals 9 instead of 5.","The second shot now deals 17 extra damage.","Every third hit triggers 11 moon damage."};
    public bool phase;
    public int variant, xp, rank = 1, bonusXP, paid, room, loot, rareWins;
    public int[] choices, events = new int[0];
    public bool[] linked = new bool[6], medals = new bool[6];
    public bool endless, retired;
    public string progress { get { return endless ? "Endless " + level : level + " / "+limit; } }
    public static string[] forms = { "", "Golden", "Corrupted", "Enraged" };
    public static string[] variantInfo = { "", "+18% HP   •   +30 gold", "+25% HP   •   bonus gear", "+4 damage   •   +18 gold" };
    public static string[] sets = { "Bastion", "Eagle eye", "Blood pact", "War machine", "Bonfire", "Overcharge" };
    public static string[] benefits = { "+2 armor", "+5% accuracy", "+2 HP per hit", "+4 damage", "+18 HP after wins", "+1 starting energy" };
    public static int[][] parts = { new[] { 14, 5, 25, 29, 37 }, new[] { 7, 16, 23, 28, 33, 39 }, new[] { 4, 8, 15, 35, 41 }, new[] { 3, 11, 13, 20, 38 }, new[] { 10, 18, 22, 34 }, new[] { 24, 31, 36, 27 } };
    public static string[] badges = { "First blood", "Perfect duel", "Collector", "Variant hunter", "Vault breaker", "Beyond the vault" };
    public static string[] tasks = { "Defeat a guardian", "Win without a miss", "Activate a gear set", "Defeat three variants", "Clear ten guardians", "Defeat 15 in one run" };
    public static string[] gifts = { "+5 starting gold", "Start with a True sight", "+1 armor", "Start with a Giant's brew", "+12 max HP", "+1 damage, +1 MR" };
    public static string[] upgrades = { "Sharpen", "Fortify", "Precision", "Ambush", "Vigor", "Channel", "Leech", "Trade" };
    public static string[] boosts = { "+3 damage", "+2 armor", "+4% hit chance", "+10% critical chance", "+28 HP and max HP", "+14 signature damage", "+1 HP per hit", "+9 gold per victory" };
    public static int SetOf(int i) { return Array.FindIndex(parts, p => p.Contains(i)); }
    public void CheckSets()
    {
        for (int j = 0; j < sets.Length; j++)
        {
            if (linked[j] || parts[j].Count(i => bag[i] > 0) < 2) continue;
            linked[j] = true; medals[2] = true;
            switch (j) { case 0: armor += 2; break; case 1: accuracy += 5; break; case 2: drain += 2; break; case 3: atk += 4; break; case 4: rest += 18; break; case 5: charge++; break; }
        }
    }
    public void Inherit(Run old)
    {
        if (old == null) return;
        medals = (bool[])old.medals.Clone(); rareWins = old.rareWins;
        if (medals[0]) gold += 5; if (medals[1]) bag[1]++; if (medals[2]) armor++; if (medals[3]) bag[2]++; if (medals[4]) Life(12); if (medals[5]) {atk++;veteran=true;}
    }
    public void ResolveVictory()
    {
        int id = boss; kills[BossIndex(id)]++; level++; best[difficulty] = Math.Max(level, best[difficulty]);
        if (level == limit) wins[difficulty]++;
        if (variant != 0) rareWins++;
        medals[0] = true; if (miss == 0) medals[1] = true; if (rareWins >= 3) medals[3] = true; if (level >= 10) medals[4] = true; if (level >= 15) medals[5] = true;
        paid = 32 + income + (variant == 1 ? 30 : variant == 3 ? 18 : 0);
        gold += paid; hp = Math.Min(max, hp + rest);
        bonusXP = dice.Next(42, 66) + (variant > 0 ? 25 : 0); xp += bonusXP;
        if (variant == 2) { int drop = DrawItem(dice.Next(200)); Equip(drop); Note("Corrupted drop   •   " + items[drop]); }
        if (level == limit) { mode = 4; return; }
        Advance();
    }
    public void Advance()
    {
        if (xp >= 100) { xp -= 100; rank++; choices = Enumerable.Range(0, 8).OrderBy(i => dice.Next()).Take(3).ToArray(); mode = 6; return; }
        // Shuffled interludes keep market visits useful without a fixed route.
        if (events.Length == 0) events = new[] { 0, 0, 0, 0, 1, 2, 3, 4, 5 }.OrderBy(i => dice.Next()).ToArray();
        room = events[0]; events = events.Skip(1).ToArray();
        if (room == 0) { mode = 2; rolled = false; Stock(); }
        else if (room == 5) mode = 7;
        else { mode = 5; loot = room == 1 ? DrawItem(dice.Next(200)) : bottles[dice.Next(10)]; }
    }
    public void Upgrade(int i)
    {
        if (mode != 6 || !choices.Contains(i)) return;
        switch (i) { case 0: atk += 3; break; case 1: armor += 2; break; case 2: accuracy += 4; break; case 3: crit += 10; break; case 4: Life(28); break; case 5: focus += 14; break; case 6: drain++; break; case 7: income += 9; break; }
        Advance();
    }
    public void TakeEvent(bool first)
    {
        if (mode != 5) return;
        switch (room)
        {
            case 1: if (first) Equip(loot); else gold += 24; break;
            case 2: if (first) hp = Math.Min(max, hp + 55); else Life(15); break;
            case 3: if (first) { if (gold < 18) return; gold -= 18; atk += 3; } else bag[loot]++; break;
            case 4: if (first) { if (hp <= 12) return; hp -= 12; gold += 38; } else bag[0]++; break;
        }
        Next();
    }
    public void ContinueEndless() { if (mode != 4 || retired) return; endless = true; Advance(); }
}






