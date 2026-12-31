using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

public partial class Run
{
    public static Random dice = new Random();
    public static string[] names = { "Knight", "Wizard", "Vampire", "Dwarf", "Clown", "Dr. Mundo","Gragas","Rammus","Trundle","Zac","Akali","Brand","Jhin","Teemo","Tryndamere","Ranger","Oracle","Alistar","Evelynn","Kog'Maw","Urgot","Warwick","Graves","Diana" };
    public static string[] skills = { "Tower guard", "Fireball", "Blood feast", "Deep strike", "Punchline", "Maximum dose","Powder keg","Spiked shell","Subjugate","Cell division","Smoke shroud","Blaze","Fourth shot","Toxic dart","Undying rage","Quickdraw","Second wind","Headbutt","Allure","Acid spit","Execution","Blood hunt","Buckshot","Moonfall" };
    public static string[] desc ={
 "Start with 2 armor. Block 1 in 4 enemy hits.",
 "Every third hit deals +6 damage.",
 "Heal 4 HP on each hit.",
 "20% critical chance. Critical hits deal triple damage.",
 "7% chance to take all unprotected boss HP on hit.",
 "Two misses in a row restore 18% of its health.",
 "Every third enemy strike deals 12 extra damage.",
 "Each nonlethal hit reflects 3 damage to you.",
 "Heals for half the damage it deals.",
 "Revives once with 25% health.",
 "After every second hit, your next attack loses 20% accuracy.",
 "Below half health, attacks deal 6 extra damage.",
 "Every fourth enemy strike deals double damage.",
 "After a miss, take 2 poison damage for two more turns.",
 "Survives one lethal blow at 1 HP and enrages for +8 damage.","Strike gains 4 damage. Every third attack grants 2 energy.","Recover 2 HP after a nonlethal miss.",
 "Every second strike knocks 2 energy off your meter.",
 "After a miss, the next attack loses 15 percentage points of accuracy.",
 "Each enemy strike adds 2 acid damage to future strikes, up to 10.",
 "Strikes deal 10 extra damage if you are below 35% HP.",
 "Below half your HP, his hits deal +5 and heal him for 5.",
 "His second shot deals +10 damage. Your next attack cannot miss.",
 "Every third hit you land triggers 6 moon damage."};
 public static readonly int[] enemies={5,6,7,8,9,10,11,12,13,14,17,18,19,20,21,22,23};
 public static int BossIndex(int id)=>id<=14?id-5:id-7;
 public static bool IsBoss(int id)=>id>=5&&id<=14||id>=17&&id<=23;
 public bool reload;
 public int limit=>order.Length;
 public int Pressure(){
 switch(boss){
 case 19:return Math.Min(miss*(phase?3:2),phase?15:10);
 case 20:return hp*100<max*(phase?50:35)?10:0;
 case 21:return hp*2<max?(phase?9:5):0;
 case 22:return miss%2==1?(phase?17:10):0;
 default:return 0;}
 }
    public static int[] life = {165,63,99,161,110,0,0,0,0,0,0,0,0,0,0,54,71},
        power = {18,8,13,16,13,0,0,0,0,0,0,0,0,0,0,8,12},
        spread = {3,2,3,4,11,0,0,0,0,0,0,0,0,0,0,2,2},
        aim = {53,74,62,57,61,0,0,0,0,0,0,0,0,0,0,80,65};
    public static string[] roles={"Armored tank","Ranged caster","Life steal","Heavy hitter","Wild damage","","","","","","","","","","","Sharpshooter","Ranged healer"};
    public int weaponSpread => limit==10?4:spread[hero];
    public int minDamage { get { return Math.Max(1,atk-weaponSpread); } }
    public int maxDamage { get { return atk+weaponSpread; } }
    public int baseChance => Math.Min(84,Math.Min(95,accuracy)-Math.Min(12,level/2));
    public int streak,barrier;
    public bool crownSpent;
    public bool sunReady => bag[9]>0 && streak>=2;
    public bool fateReady => bag[42]>0 && hits%4==3;
    public static string Passive(int id) {
        switch(id){
        case 9:return "After two misses, the next attack always hits.";
        case 40:return "Revive at 50% HP once per run.";
        case 41:return "Overhealing on hit builds up to 25 shield.";
        case 42:return "Every fourth hit is a critical hit.";
        default:return "";}
    }
    public static string Detail(int id) => effects[id]+(rarity[id]==3?"   •   "+Passive(id):"");
    int Absorb(int damage,ref string msg){
        int blocked=Math.Min(barrier,damage);barrier-=blocked;
        if(blocked>0)msg+="  Shield "+blocked+". ";
        return damage-blocked;
    }
    void Revive(ref string msg){
        if(hp>0||bag[40]==0||crownSpent)return;
        crownSpent=true;hp=(max+1)/2;burn=0;msg+="  Dawn crown! +"+hp+" HP";
    }
    public static string Technique(int h){
        switch(h){
        case 0:return "Bulwark";
        case 1:return "Chain spark";
        case 2:return "Blood draw";
        case 3:return "Shatter";
        case 4:return "Loaded dice";
        case 15:return "Deadeye";
        default:return "Purify";}
    }
    public static string TechniqueInfo(int h){
        switch(h){
        case 0:return "Add 2× armor to damage. Gain 9 shield on hit.";
        case 1:return "Add 7 damage, or deal 3× on a Fireball hit.";
        case 2:return "Heal 12 on hit. Double damage below half HP.";
        case 3:return "Double damage plus 8 per prior miss in a row.";
        case 4:return "Roll 1–4× damage. Refund 1 energy on a miss.";
        case 15:return "95% base hit. Triple damage every third attack.";
        default:return "Cleanse burn or poison before attacking. Heal 14 on hit.";}
    }
    public int basicChain;
    public const int EnergyChance=65;
    public bool guarded => basicChain>=3 && energy==6;
    public int Odds(int id){
        if(sunReady||reload||sight)return 100;
        if(id==2||id==1&&hero==15){
            int bonusAim=Math.Max(0,accuracy-aim[hero])/3;
            return Math.Max(1,Math.Min(100,(id==2?97:95)+bonusAim)-(baseChance-chance));
        }
        if(id==1)return Math.Min(98,Math.Max(1,chance+(hero==3?27:hero==0?30:hero==4?22:18)));
        return Math.Max(1,chance-(guarded?25:0));
    }
    // The first five attack choices each release one more segment of the boss bar.
    public int ProtectedHP(int attackNumber)=> (bmax*Math.Max(0,6-attackNumber)*4+99)/100;
    public int DamageLimit(int id,int attackNumber){
        int available=Math.Max(0,bhp-ProtectedHP(attackNumber));
        return hero==15&&id==2?Math.Min(available,bmax/2):available;
    }
    public int Damage(int value,int id,int wild=1,bool critHit=false,bool resolving=false,int hpBefore=-1){
        int d=value*(brew?2:1)*(critHit?(hero==3?3:2):1);
        bool fire=hero==1&&(hits+(resolving?0:1))%3==0;
        if(id==1)switch(hero){
            case 0:d+=Armor*2;break;
            case 1:d=fire?d*3:d+7;break;
            case 2:d=(hpBefore<0?hp:hpBefore)*2<max?d*2:d+4;break;
            case 3:d=d*2+8*streak;break;
            case 4:d*=wild;break;
            case 15:d*=(turn+(resolving?0:1))%3==0?3:2;break;
            case 16:d+=6;break;
        }
        if(id==2){
            // One impact, even with multi-projectile visuals. Count on-hit effects once.
            switch(hero){
                case 0:d=2*d+4*Armor+(resolving?barrier:Math.Max(0,barrier-(burn>0?2:0)));break;
                case 1:d=(fire?6:4)*d+16;break;
                case 2:d=4*d+(max-(hpBefore<0?hp:hpBefore))/4;break;
                case 3:d=maxDamage*(brew?2:1)*(critHit?3:1)*4+16*streak;break;
                case 4:d*=Math.Max(5,Math.Min(8,wild));break;
                case 15:d*=bhp*100L<=bmax*35L?9:7;break;
                case 16:d=3*d+12;break;
            }
            d+=focus;
        }
        if(fire)d+=6;
        if(hero==15&&id==0)d+=4;
        return Math.Min(DamageLimit(id,turn+(resolving?0:1)),Mitigate(id==0&&guarded?d/2:d,DefenseAgainst(id)));
    }

    public static string[] items = { "Red tonic", "True sight", "Giant's brew", "Honed edge", "Oak heart", "Chain links", "Lucky tooth", "Glass eye", "Ruby fang", "Sunsteel", "Grave moss", "War banner", "Fleet boots",
"Rust cleaver", "Iron bark", "Wolf hide", "Hawk lens", "Fox tail", "Camp ember", "Tin crown", "Ash spear", "Elk horn", "Silk wrap", "Old compass", "Flint star", "Frost mail", "Lion crest", "Gilded dice", "Night bow", "Stone mask", "Wisp jar", "Storm drum", "Thorn ring", "Moon ribbon", "Salt charm", "Blood pearl", "Star prism", "Dragon scale", "Reaper axe", "Wind cloak", "Dawn crown", "Void heart", "Fate shard", "Royal nectar", "Spark vial", "Iron elixir", "Rage serum", "Phoenix tea", "Mist draught", "Wild honey" };
    public static string[] effects = { "Heal 38 HP", "Guarantee your next hit", "Double your next hit", "+3 damage", "+24 max HP and heal 24", "+2 armor", "+9% critical chance", "+4% accuracy", "+1 healing on hit", "+7 damage", "Heal 12 extra after wins", "+2 damage and +4% crit", "+2% accuracy and +1 armor",
"+2 damage, +3 armor pen", "+1 armor", "+18 max HP", "+2% accuracy, +2 magic pen", "+6% crit", "+8 HP after wins", "+4 gold per win", "+1 damage, +3% crit, +2 armor pen", "+10 max HP, +1 damage", "+10 max HP, +5 rest, +2 MR", "+1% hit, +4% crit, +2 magic pen", "+7 signature damage", "+8 max HP, +1 armor, +2 MR", "+2 damage, +14 max HP", "+6 gold per win, +4% crit", "+2 damage, +2% hit, +3 armor pen", "+20 max HP, +1 armor", "+1 energy at battle start", "+12 signature damage, +3 magic pen", "+1 armor, +8% crit", "+3% hit, +5% crit, +4 magic pen", "+16 rest, +10 max HP, +3 MR", "+2 healing per hit", "+20 signature damage, +5 magic pen", "+2 armor, +22 max HP, +3 MR", "+4 damage, +6% crit, +5 armor pen", "+5% hit, +1 armor, +2 MR", "+60 max HP, +3 armor", "+4 healing per hit", "+8% hit, +18% crit", "Heal 70 HP", "+3 energy once per fight", "Block the next strike", "Next hit is critical", "Heal 22 and clear burn", "Clear veil and heal 18", "+15 HP, +1 energy once/fight" };
    public static int[] price = { 13, 10, 11, 24, 21, 27, 20, 29, 23, 48, 20, 24, 26,
18, 16, 17, 18, 16, 15, 17, 17, 18, 18, 17, 16, 19, 25, 24, 26, 25, 22, 24, 23, 25, 23, 33, 33, 34, 35, 35, 55, 55, 55, 22, 13, 11, 14, 9, 8, 10 };
    public int energy = 3, charge, focus, income;
    public bool ward, rage, spark, honey;
    public int[] shelf;
    public static int[] bottles = { 0, 1, 2, 43, 44, 45, 46, 47, 48, 49 };
    public static bool Potion(int i) { return i < 3 || i >= 43; }
    void Life(int n) { hp += n; max += n; }
    public static string[] moves = { "Iron citadel", "Supernova", "Blood moon", "Worldbreaker", "Jackpot", null, null, null, null, null, null, null, null, null, null, "Kill shot", "Sanctuary" };
    public static string[] perks = {
        "2× + 4× armor + current shield. Fill shield to 25.",
        "4× + 16 damage. On a Fireball hit, 6× + 16.",
        "4× + 25% of missing HP. Heal 32.",
        "4× max roll + 16 per consecutive miss.",
        "Roll 5–8× damage. A 5× roll refunds 2 energy.",
        null,null,null,null,null,null,null,null,null,null,
        "7×, or 9× at ≤35% HP. Capped at half the boss’s max HP.",
        "3× + 12. Cleanse, heal 30 and block the next strike."
    };
    public int hero, hp, max, atk, armor, accuracy, crit, drain, rest, gold, level, bhp, bmax, low, high, hits, miss, chain, burn, turn, mode;
    public int[] order, stock, bag;
    public bool revive, sight, brew, veil, rolled;
    public List<string> log = new List<string>();
    public int boss { get { return order[level % limit]; } }
    public int chance { get { return sight ? 100 : baseChance - (phase && boss == 14 ? 8 : 0) - (veil ? (boss==18?(phase?25:15):20) : 0); } }
    public int bonus { get { return boss == 9 && phase ? 5 : boss == 11 && phase ? 6 : boss == 14 && revive ? 8 : boss == 6 && (miss + 1) % (phase ? 2 : 3) == 0 ? 12 : 0; } }
    public int mult { get { return boss == 12 && (miss + 1) % (phase ? 3 : 4) == 0 ? 2 : 1; } }
    public int incoming(int n) { return Mitigate(n * mult + bonus + Pressure(),MagicBoss(boss)?MR:Armor); }
    public Run() { }
    public int difficulty;
    public int[] kills = new int[17], seen = new int[17], runs = new int[3], wins = new int[3], best = new int[3];
    public int total { get { return kills.Sum(); } }
    public bool critical;
    public static string[] levels = { "Easy", "Hard", "Nightmare" };
    public void Encounter() { seen[BossIndex(boss)]++; }
    public Run(int h, int diff = 0, Run old = null)
    {
        difficulty = diff;
        if (old != null) { kills = (int[])old.kills.Clone(); seen = (int[])old.seen.Clone(); runs = (int[])old.runs.Clone(); wins = (int[])old.wins.Clone(); best = (int[])old.best.Clone(); }
        runs[diff]++; hero = h; hp = max = life[h]; atk = power[h]; accuracy = aim[h]; armor=h==0?2:0;crit = h == 3 ? 20 : 10; drain = h == 2 ? 4 : 0; rest = 8;
        order = enemies.OrderBy(i => dice.Next()).ToArray();
        bag = new int[items.Length]; bag[0] = 2; bag[1] = bag[2] = 1; Inherit(old); if (total >= 3) Equip(14); if (total >= 10) Equip(24); if (total >= 25) Equip(30); Next();
    }
    public void Note(string s) { log.Insert(0, s); if (log.Count > 8) log.RemoveAt(8); }
    public void Next()
    {
        if (level > 0 && level % limit == 0) { int prev = order[limit-1]; do { order = enemies.OrderBy(i => dice.Next()).ToArray(); } while (order[0] == prev); }
        basicChain=0;reload=false;streak=barrier=0;phase = false; variant = dice.Next(100) < 18 ? dice.Next(1, 4) : 0;
        mode = 1; energy = Math.Min(6, 3 + charge); ward = rage = spark = honey = false; hits = miss = chain = burn = turn = 0; revive = sight = brew = veil = false;
        bhp = bmax = dice.Next(39, 52) + level * 11 + Math.Min(level,16)*level/5 + (boss == 5 ? 20 : 0);
        low = dice.Next(17, 22) + level * 3 + Math.Min(level,16)*level/5; high = low + dice.Next(4, 9);
        bmax = bhp = bmax * (100 + 4 * difficulty) / 100; low += difficulty * 5; high += difficulty * 5;
        if (endless) { int depth = level - limit + 1; bmax += depth * 24; low += depth; high += depth; }
        if (variant == 1) bmax = bmax * 118 / 100; if (variant == 2) bmax = bmax * 125 / 100; if (variant == 3) { low += 4; high += 4; }
        bhp = bmax; Encounter();
        log.Clear(); Note(names[boss] + " bars the path. A miss lets it strike.");
    }
    public void Stock() { shelf = new[] { 0 }.Concat(bottles.Skip(1).OrderBy(i => dice.Next()).Take(2)).ToArray(); stock = Enumerable.Range(3, 40).Where(i => rarity[i] < 3).OrderBy(i => dice.Next()).Take(3).ToArray(); }
    public void Buy(int i)
    {
        if (mode != 2 || gold < price[i] || !(Potion(i) ? shelf.Contains(i) : stock.Contains(i))) return;
        gold -= price[i]; if (!Potion(i)) stock[Array.IndexOf(stock, i)] = -1;
        Equip(i);
    }
    public static int[] rarity = { 0, 0, 0, 1, 0, 2, 0, 2, 1, 3, 0, 1, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 3, 3, 3, 0, 0, 0, 0, 0, 0, 0 };
    public static int[] odds = { 7, 5, 3, 1 };
    public static int DrawItem(int roll)
    {
        for (int i = 3; i < 43; i++) { roll -= odds[rarity[i]]; if (roll < 0) return i; }
        throw new ArgumentOutOfRangeException();
    }
    public int Spin()
    {
        if (mode != 2 || gold < 22) return -1;
        gold -= 22; int item = DrawItem(dice.Next(200)); Equip(item); return item;
    }
    void Equip(int i)
    {
        bag[i]++; CheckSets();
        switch (i)
        {
            case 13: atk += 2; break;
            case 14: armor++; break;
            case 15: Life(18); break;
            case 16: accuracy += 2; break;
            case 17: crit += 6; break;
            case 18: rest += 8; break;
            case 19: income += 4; break;
            case 20: atk++; crit += 3; break;
            case 21: Life(10); atk++; break;
            case 22: Life(10); rest += 5; break;
            case 23: accuracy++; crit += 4; break;
            case 24: focus += 7; break;
            case 25: Life(8); armor++; break;
            case 26: atk += 2; Life(14); break;
            case 27: income += 6; crit += 4; break;
            case 28: atk += 2; accuracy += 2; break;
            case 29: Life(20); armor++; break;
            case 30: charge++; break;
            case 31: focus += 12; break;
            case 32: armor++; crit += 8; break;
            case 33: accuracy += 3; crit += 5; break;
            case 34: rest += 16; Life(10); break;
            case 35: drain += 2; break;
            case 36: focus += 20; break;
            case 37: armor += 2; Life(22); break;
            case 38: atk += 4; crit += 6; break;
            case 39: accuracy += 5; armor++; break;
            case 40: Life(60); armor += 3; break;
            case 41: drain += 4; break;
            case 42: accuracy += 8; crit += 18; break;
            case 3: atk += 3; break;
            case 4: max += 24; hp += 24; break;
            case 5: armor += 2; break;
            case 6: crit += 9; break;
            case 7: accuracy += 4; break;
            case 8: drain++; break;
            case 9: atk += 7; break;
            case 10: rest += 12; break;
            case 11: atk += 2; crit += 4; break;
            case 12: accuracy += 2; armor++; break;
        }
    }
    public bool Can(int i)
    {
        if (bag[i] <= 0 || mode != 1) return false;
        switch (i)
        {
            case 1: return !sight;
            case 2: return !brew;
            case 44: return !spark && energy < 6;
            case 45: return !ward;
            case 46: return !rage;
            case 47: return hp < max || burn > 0;
            case 48: return hp < max || veil;
            case 49: return !honey && (hp < max || energy < 6);
            default: return hp < max;
        }
    }
    public void Drink(int i)
    {
        if (!Can(i)) return; bag[i]--; if (i == 0) hp = Math.Min(max, hp + 38); if (i == 1) sight = true; if (i == 2) brew = true;
        switch (i)
        {
            case 43: hp += 70; break;
            case 44: energy += 3; spark = true; break;
            case 45: ward = true; break;
            case 46: rage = true; break;
            case 47: hp += 22; burn = 0; break;
            case 48: hp += 18; veil = false; break;
            case 49: hp += 15; energy++; honey = true; break;
        }
        hp = Math.Min(max, hp); energy = Math.Min(6, energy); Note(items[i] + "   /   " + effects[i]);
    }
    public int last, heal;
    public bool hit;
    public void Attack(bool heavy, bool special = false)
    {
        int cost = special ? 6 : heavy ? 3 : 0;
        if (mode != 1 || energy < cost) return;
        int startHP=hp;
        energy -= cost;
        if(cost>0&&hero==16)burn=0;
        critical = false; turn++; int odds = Odds(special?2:heavy?1:0);
        int roll = dice.Next(1, 101); hit = roll <= odds; reload=false; veil = false; sight = false;
        string msg = "Roll " + roll + " / " + odds + "   "; heal = 0;
        if (burn > 0) { int fire=Absorb(2,ref msg); hp-=fire;burn--;msg+=(boss==13?"Poison -":"Burn -")+fire+". ";Revive(ref msg); }
        if (hp <= 0) { hit = false; last = 2; mode = 3; Note(msg); return; }
        if (hit)
        {
            critical = rage || fateReady || dice.Next(100) < crit;hits++; rage = false;
            int value=dice.Next(minDamage,maxDamage+1);
            int wild=hero==4&&cost>0?(special?dice.Next(5,9):dice.Next(1,5)):1;
            last=Damage(value,special?2:heavy?1:0,wild,critical,true,startHP);
            chain=streak=0;
            if(special && turn<6 && bhp-last==ProtectedHP(turn))sight=true;
            if(cost==3&&hero==0)barrier=Math.Min(25,barrier+9);
            brew=false;
            if(cost>0)msg=(special?moves[hero]:Technique(hero))+(sight?" • Sure hit ready. ":"   ");
            
            if(special)switch(hero){
                case 0:barrier=25;msg+="Shield 25. ";break;
                case 1:if(hits%3==0)msg+="6×! ";break;
                case 4:msg+=wild+"×! ";if(wild==5){energy+=2;msg+="+2 energy. ";}break;
                case 15:if(bhp*100L<=bmax*35L)msg+="9×! ";break;
                case 16:ward=true;msg+="Ward! ";break;
            }
            
            if (hero == 1 && hits % 3 == 0) { msg += "Fireball! "; }
            if (hero == 4 && dice.Next(100) < 7) { last = DamageLimit(heavy?1:special?2:0,turn); msg += "Punchline! "; }
            bhp-=last;int healing=drain+(special?(hero==2?32:hero==16?30:0):heavy?(hero==2?12:hero==16?14:0):0);heal=Math.Min(max-hp,healing);hp+=heal;
            if(bag[41]>0)barrier=Math.Min(25,barrier+healing-heal);
            msg += (critical ? "Crit " : "Hit ") + last + (heal > 0 ? "   +" + heal + " HP" : "");
            if (bhp <= 0 && !revive && (boss == 9 || boss == 14)) { revive = true; bhp = boss == 9 ? bmax / 4 : 1; msg += "   " + skills[boss] + "!"; }
            if (bhp > 0 && boss == 7) { int thorn = phase ? 5 : 3; thorn=Absorb(thorn,ref msg);hp -= thorn; msg += "   Thorns -" + thorn; }
            if(boss==23&&bhp>0&&hits%3==0){int pulse=Absorb(phase?11:6,ref msg);hp-=pulse;msg+="  Moonfall -"+pulse;}
            if (boss == 10 && (phase || hits % 2 == 0)) veil = true;
        }
        else
        {
            last = incoming(dice.Next(low, high + 1)); miss++; chain++;streak++;
            if (ward) { ward = false; last = 0; msg += "Ward!"; }
            else if (hero == 0 && dice.Next(4) == 0) { last = 0; msg += "Blocked!"; }
            else {last=Absorb(last,ref msg);msg += "Miss   -" + last + " HP";}
            hp -= last; if (hero == 16 && hp > 0) { int recover = Math.Min(max - hp, 2); hp += recover; msg += "  +" + recover + " HP"; }
            if(boss==17&&miss%(phase?1:2)==0&&last>0){energy=Math.Max(0,energy-2);msg+="  Headbutt!";}
            if(boss==18)veil=true;
            if(boss==21&&(hp+last)*2<max&&last>0)heal=phase?9:5;
            if(boss==22&&miss%2==0)reload=true;
            if (boss == 5 && chain == 2) { chain = 0; heal = bmax * 18 / 100; }
            if (boss == 5 && phase) heal += 4; if (boss == 8) heal = phase ? last : last / 2;
            if ((boss == 13 || boss == 11 && phase) && last > 0) burn = boss == 13 && phase ? 4 : 2;
            heal = Math.Min(heal, bmax - bhp); bhp += heal; if (heal > 0) msg += "   Foe +" + heal;
        }
        if(hero==4&&cost==3&&!hit){energy++;msg+="  +1 energy.";}
        if(hero==15 ? turn%3==0 : hit && cost==0 && dice.Next(100)<EnergyChance){
            int gain=Math.Min(2,6-energy);
            energy+=gain;
            if(gain>0)msg+="  +"+gain+" energy.";
        }
        basicChain=cost==0?Math.Min(3,basicChain+1):0;
        Revive(ref msg);Note(msg);
        if (!phase && bhp > 0 && bhp * 2 <= bmax) { phase = true; Note("Phase II   •   " + phases[BossIndex(boss)]); }
        if (hp <= 0) mode = 3;
        else if (bhp <= 0) ResolveVictory();
    }
    public static string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Duskvault", "run.xml");
    static XmlSerializer xml = new XmlSerializer(typeof(Run));
    public static Run Load() { try { using (var f = File.OpenRead(path)) { var run = (Run)xml.Deserialize(f); Array.Resize(ref run.bag, items.Length);Array.Resize(ref run.kills,17);Array.Resize(ref run.seen,17); if (run.shelf == null) run.shelf = new[] { 0, 1, 2 }; if (run.runs.Sum() == 0) { run.runs[0] = 1; run.best[0] = run.level; if (run.level == run.limit) run.wins[0] = 1; for (int j = 0; j < Math.Min(run.level,run.limit); j++) { run.seen[BossIndex(run.order[j])]++; run.kills[BossIndex(run.order[j])]++; } if (run.mode == 1 || run.mode == 3) run.Encounter(); } if (run.mode == 1 && run.bhp * 2 <= run.bmax) run.phase = true; if (run.mode == 2 && run.paid == 0) run.paid = 32 + run.income; if (run.total > 0) run.medals[0] = true; if (run.wins.Sum() > 0) run.medals[4] = true; run.CheckSets(); return run; } } catch { return null; } }
    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var f = File.Create(path + ".tmp")) xml.Serialize(f, this);
        if (File.Exists(path)) File.Replace(path + ".tmp", path, null); else File.Move(path + ".tmp", path);
    }
}


















