using System;
using System.Linq;
using static Run;
partial class Game {
 bool journal,intel;
 void Vital(int y,int current,int maximum,int color){
   Box(330,y,492,30,shade(color,66),0x100f1e);
   R(333,y+3,486*current/maximum,24,shade(color,43));
   R(333,y+3,486*current/maximum,3,color);
   if(y==110 && r.turn<5){
      int w=486*r.ProtectedHP(r.turn+1)/maximum;
      R(333,y+3,w,24,0x354871);R(333,y+3,w,3,0x86bcff);
      for(int i=1;i<6-r.turn;i++)R(333+w*i/(5-r.turn),y+4,2,22,ink);
   }
   T(current+" / "+maximum+" HP",330,y,492,30,19,white);
 }
 void Battle(){
    int b=r.boss;
    R(0,66,1152,85,panel);R(0,150,1152,1,line);
    T((r.variant==0?"":forms[r.variant]+" ")+names[b],294,68,564,39,27,hue[b],true,true);
    Vital(110,r.bhp,r.bmax,red);
    T(r.incoming(r.low)+"–"+r.incoming(r.high)+" incoming",16,86,272,40,18,white);
    Btn(r.phase?"Phase II  •  "+skills[b]:skills[b],868,86,258,41,()=>intel=true,Keys.B);
    double dt=t-strike;
    int leap=motion&&dt<.33?(int)(76*Math.Sin(dt*9.52)):0;
    bool ranged=Ranged(r.hero);
    int heroX=376+(r.hit?(ranged?0:leap):-leap/6);
    bool shooter=MagicBoss(b)||b==12||b==20||b==22;
    int bossX=776+(r.hit?(ranged?(motion&&dt>.27&&dt<.45?(int)(14*Math.Sin((dt-.27)*17)):0):leap/5):shooter?0:-leap);
    R(258,453,236,12,ink);R(636,453,280,12,ink);
    if(r.variant>0){
       int tint=r.variant==1?gold:r.variant==2?0xca80ff:red;
       for(int i=0;i<18;i++)D(776+(int)(Math.Sin(7*i)*155),453-(int)(i*47+t*48)%231,3+i%4,tint);
       R(649,458,254,3,tint);
    }
    Sprite(r.hero,heroX,462,8);Sprite(b,bossX,462,8,true);
    if(motion&&!r.hit&&shooter&&dt<.27){
       for(int i=0;i<7;i++){
          int x=682-(int)(Math.Max(0,dt-i*.011)*1010);
          D(x,331,14-i*2,i==0?white:hue[b]);
       }
    }
    Effects(dt);
    if(motion&&(r.hit?ranged:shooter))dt-=.27;
    if(dt>=0&&dt<.88&&(!motion||!r.critical)){
      int x=r.hit?bossX:heroX,y=254-(int)(dt*68);
      T(splash,x-99,y+3,200,53,40,ink);T(splash,x-100,y,200,53,40,r.hit?white:red);
    }

    R(0,475,1152,245,ink);R(0,475,1152,2,line);
    T(names[r.hero],120,490,194,36,22,hue[r.hero],true,true);
    Vital(495,r.hp,r.max,mint);
    T("Energy   "+r.energy+" / 6",840,478,218,33,18,0x86bcff);
    for(int i=0;i<6;i++)Box(853+i*33,516,28,12,0x425da0,i<r.energy?0x659aff:panel);
    Actions();
    if(r.guarded){Box(359,386,434,36);T("Guard active   •   Spend energy to break it",360,386,432,36,17,gold);}
    string status=string.Join("   •   ",new[]{r.ward?"Ward":null,r.rage||r.fateReady?"Critical hit ready":null,r.sunReady?"Sunsteel ready":null,r.reload?"Reload • Sure hit":null,r.barrier>0?"Shield "+r.barrier:null,r.burn>0?(b==13?"Poison ":"Burn ")+r.burn:null,r.brew?"Double damage":null,r.crownSpent&&dt<1.2&&r.log[0].Contains("Dawn crown")?"Revived":null,r.sight?"Sure hit":null,r.veil?(b==18?"Charmed":"Veiled"):null}.Where(v=>v!=null));
    if(status!=""){Box(357,428,438,36);T(status,362,428,428,36,16,gold);}
    ActionTip();
    FighterTip(b);
 }
 void FighterTip(int b){
    if(gear||journal||intel||confirm||chest)return;
    if(r.turn<5&&new UnityEngine.Rect(330,108,492,34).Contains(mouse)){
        Rounded(336,153,480,69,10,ink);
        T("Protected HP   •   "+r.ProtectedHP(r.turn+1),340,156,472,30,17,0x95c4ff);
        T("Each attack removes one segment. Finish on turn 6 or later.",340,187,472,30,15,white);
        return;
    }
    bool player=new UnityEngine.Rect(236,183,282,284).Contains(mouse);
    if(!player&&!new UnityEngine.Rect(626,183,304,284).Contains(mouse))return;
    int x=player?14:894,id=player?r.hero:b;
    Rounded(x,232,244,218,14,ink);
    T(skills[id],x+6,242,232,34,19,hue[id]);
    T(player?desc[id]:r.phase?phases[BossIndex(b)]:desc[b],x+10,278,224,70,16);
    T("Armor "+(player?r.Armor:r.BossArmor)+"   •   Magic resist "+(player?r.MR:r.BossMR),x+4,350,236,30,15,gold);
    T(player?Math.Min(100,r.crit)+"% crit   •   Level "+r.rank+"   •   "+r.xp+" XP":(MagicBoss(b)?"Magic":"Physical")+" attacks   •   Turn "+(r.turn+1),x+4,380,236,28,15,dim);
    T(player&&r.hero==15?"Energy in "+(3-r.turn%3)+" attack"+(r.turn%3==2?"":"s"):player?"Armor pen "+r.ArmorPen+"   •   Magic pen "+r.MagicPen:levels[r.difficulty]+(r.phase?"   •   Phase II":"   •   Phase I"),x+3,407,238,30,15,mint);
 }

 void Info(){
    buttons.Clear();Fill(new UnityEngine.Rect(0,0,1152,720),new UnityEngine.Color(0,0,0,.72f));
    Box(201,86,750,548);int b=r.boss;
    T(journal?"Combat log":names[b]+"   •   "+skills[b],222,112,708,56,31,gold,true,true);
    if(journal){
        for(int i=0;i<r.log.Count;i++){R(232,186+i*44,688,41,ink);T(r.log[i],238,186+i*44,676,41,17,i==0?mint:white);}
    }else{
        Sprite(b,576,313,4,true);
        T(desc[b],230,333,692,50,18);
        T("Phase II at 50% HP   •   "+phases[BossIndex(b)],226,387,700,61,17,red);
        T(forms[r.variant]+"   "+variantInfo[r.variant],225,456,702,36,16,gold);
        T("Armor "+plating[b]+" − "+r.ArmorPen+" pen  •  Physical −"+Reduction(r.BossArmor)+"%      MR "+resist[b]+" − "+r.MagicPen+" pen  •  Magic −"+Reduction(r.BossMR)+"%",210,496,732,29,16,white);
        T("Each point blocks 3%, up to 60%. Attack previews include defenses.",216,524,720,28,15,dim);
    }
    Link(0,0,0,0,()=>journal=intel=false,journal?Keys.L:Keys.B);
    Btn("Back to battle",406,562,340,49,()=>journal=intel=false,Keys.Escape,true);
 }
}
















