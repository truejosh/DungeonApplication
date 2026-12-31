using UnityEngine;
using static Run;
partial class Game {
 static readonly Keys[] attackKeys={Keys.A,Keys.S,Keys.D};
 static readonly string[] quickNames={"Heal 38","Sure hit","×2 power"};
 static readonly string[] quickInfo={"Restore up to 38 HP.","Your next attack cannot miss, including a signature.","Double base damage on your next hit. Misses keep the bonus."};
 int tipIndex;
 static void Rounded(int x,int y,int w,int h,int radius,int color){
    GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,C(color),0,radius);
 }
 string MoveName(int i)=>i==0?"Strike":i==1?Technique(r.hero):moves[r.hero];
 void Actions(){
    tipIndex=-1;
    for(int j=0;j<3;j++){
       int id=j,x=177+270*j,cost=id*3;
       bool on=r.energy>=cost;
       bool over=new Rect(x,553,258,96).Contains(mouse);
       if(over)tipIndex=id;
       if(on)Link(x,553,258,96,()=>Swing(id==1,id==2),attackKeys[id]);
       int col=on?ink:0xc5c5da;
       Rounded(x,557,258,96,18,on?0xb97421:0x26243d);
       Rounded(x,553,258,96,18,on?(over?0xffe08b:0xffc83d):(over?0x484662:0x353350));
       Rounded(x+212,559,39,39,20,on?0x384cd0:0x374f9b);
       T(cost.ToString(),x+212,559,39,39,22,white);
       int min=r.Damage(r.minDamage,id,1,r.rage||r.fateReady),max=r.Damage(r.maxDamage,id,id==2?8:4,r.rage||r.fateReady);
       T(r.Odds(id)+"%",x+49,556,160,27,19,col);
       T(MoveName(id).ToUpperInvariant(),x+10,582,238,33,22,col);
       T((min==max?min.ToString():min+"–"+max)+" DMG",x,615,258,29,18,col);
       bool usable=r.Can(id),hover=new Rect(x,661,258,44).Contains(mouse);
       if(hover)tipIndex=id+3;
       if(usable)Link(x,661,258,44,()=>{r.Drink(id);Save();},Keys.D1+id);
       Rounded(x,661,258,44,10,hover?line:panel);
       IconArt(id,x+27,683,2);
       T(quickNames[id],x+46,661,160,44,17,usable?white:dim);
       T("×"+r.bag[id],x+203,661,50,44,17,usable?gold:dim);
    }
 }
 void ActionTip(){
    if(tipIndex<0||gear||journal||intel||confirm||chest)return;
    int i=tipIndex%3,x=i==2?917:11;
    bool drink=tipIndex>=3;
    string title=drink?items[i]+"   ["+(i+1)+"]":MoveName(i)+"   ["+attackKeys[i]+"]";
    string effect=drink?quickInfo[i]:i==0?(r.guarded?"Half damage and −25% accuracy. Spend energy to break guard.":r.hero==15?desc[15]:EnergyChance+"% chance to gain 2 energy on a hit."):i==1?TechniqueInfo(r.hero):MoveInfo(r.hero);
    string hint=drink?(r.Can(i)?"Use without spending a turn":r.bag[i]==0?"Out of stock":i==0?"Already at full health":"Already active"):
       DamageType(r.hero,i)+"   •   −"+Reduction(r.DefenseAgainst(i))+"%"+(r.energy<i*3?"   •   Need "+(i*3-r.energy):"");
    Rounded(x,305,224,160,14,ink);
    T(title,x+6,313,212,31,18,gold);
    T(effect,x+8,345,208,80,16,white);
    T(hint,x+4,428,216,29,14,0x95c4ff);
 }
}


















