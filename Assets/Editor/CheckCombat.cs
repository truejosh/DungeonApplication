using System;
using System.Linq;
using System.Text;
using UnityEditor;

public static class CheckCombat {
    static readonly int[] priority={2,0,5,4,3,1,6,7};

    [MenuItem("Duskvault/Simulate combat")]
    public static void Test(){
        var original=Run.dice;
        try {
            Validate();
            var report=new StringBuilder();
            for(int strategy=0;strategy<6;strategy++){
                int fights=0,turns=0,wins=0;
                foreach(int hero in new[]{0,1,2,3,4,15,16}){
                    Run.dice=new Random(971+hero);
                    for(int j=0;j<500;j++){
                        var old=new Run(0);
                        old.kills[0]=25;
                        Array.Fill(old.medals,true);
                        var r=new Run(hero,Math.Max(0,strategy-3),strategy==0?null:old);
                        while(r.mode!=3&&r.mode!=4){
                            if(r.mode==6){r.Upgrade(r.choices.OrderBy(i=>Array.IndexOf(priority,i)).First());continue;}
                            if(r.mode==5){r.TakeEvent(r.room==1||r.room==2&&r.hp<r.max-40);continue;}
                            if(r.mode==7)r.Next();
                            if(r.mode==2){
                                foreach(int i in r.stock.ToArray())r.Buy(i);
                                while(r.gold>=Run.price[0])r.Buy(0);
                                r.Next();
                            }
                            if(r.hp<=r.max-38&&r.Can(0))r.Drink(0);
                            if(r.bhp>=65&&r.bag[1]>0&&r.energy>=3&&r.energy<6){r.Drink(1);r.Drink(2);}
                            bool special=strategy!=1&&strategy!=2&&r.energy==6;
                            bool middle=strategy!=1&&!special&&r.energy>=3&&(strategy==2||r.sight||r.Odds(1)==100||r.streak>=2);
                            int id=special?2:middle?1:0;
                            int lo=r.Damage(r.minDamage,id),hi=r.Damage(r.maxDamage,id,id==2?8:4);
                            r.Attack(middle,special);
                            if(r.hit&&!r.critical&&hero!=4&&(r.last<lo||r.last>hi))throw new Exception("Preview mismatch");
                            if(id==2&&hero==15&&r.hit&&r.last>r.bmax/2)throw new Exception("Kill Shot cap");
                            if(r.mode!=1){
                                if(r.mode!=3&&r.turn<6)throw new Exception("Early win");
                                turns+=r.turn;fights++;
                            }
                        }
                        if(r.mode==4)wins++;
                    }
                }
                var label=new[]{"Fresh","Strike only","Middle priority","Mixed Easy","Mixed Hard","Mixed Nightmare"}[strategy];
                report.AppendLine($"{label}   {fights} fights, {turns/(double)fights:F3} turns, {wins} clears / 3500");
            }
            UnityEngine.Debug.Log(report.ToString());
        }finally{Run.dice=original;}
    }
    static void Validate(){
        Run.dice=new Random(227);
        foreach(int hero in new[]{0,1,2,3,4,15,16}){
            var r=new Run(hero);
            if(r.Odds(2)!=97||r.Odds(1)>=100)throw new Exception("Base hit chance");
            r.accuracy+=9;
            if(r.Odds(2)!=100)throw new Exception("Accuracy stacking");
            r.accuracy-=9;
            r.energy=6;r.sight=true;r.turn=5;r.rage=true;r.brew=true;r.focus=999;
            r.bhp=r.bmax=101;
            r.Attack(false,true);
            if(!r.hit||r.sight)throw new Exception("True sight consumption");
            if(hero==15&&r.bhp!=51)throw new Exception("Buffed Kill Shot");
        }
        var heroRun=new Run(0);
        heroRun.order[0]=7;
        heroRun.bag[13]=3;
        heroRun.bag[34]=2;
        if(heroRun.BossArmor!=0||heroRun.MR!=7)throw new Exception("Gear modifiers");
    }
}
