#if DUSKVAULT_PREVIEW
using System.Collections;
using UnityEngine;
using System.IO;
partial class Game {
 Vector2 previewMouse=new Vector2(-1,-1);
 bool gallery;
 void Gallery(){
    R(0,0,1152,720,ink);
    for(int j=0;j<18;j++){
        int k=j==0?0:Run.enemies[j-1],x=8+j%6*190,y=6+j/6*238;
        R(x,y,184,232,panel);
        Sprite(k,x+92,y+184,5,true);
        T(Run.names[k],x,y+190,184,32,18,j==0?gold:white);
    }
 }
 IEnumerator Start(){
    Application.runInBackground=true;
    Screen.SetResolution(1152,720,false);
    muted=true;
    yield return new WaitForSecondsRealtime(1);
    r=new Run(0);screen=1;
    yield return Frame("Heroes");
    for(int i=0;i<17;i++)r.seen[i]=1;screen=2;entry=0;
    yield return Frame("Bestiary");
    menu=false;r.order[0]=5;r.Next();r.variant=0;
    yield return Frame("Battle");
    previewMouse=new Vector2(310,610);yield return Frame("Strike");
    previewMouse=new Vector2(575,685);yield return Frame("Potion");
    previewMouse=new Vector2(-1,-1);
    journal=true;yield return Frame("Log");journal=false;
    r=new Run(15);r.order[0]=23;r.Next();r.variant=0;
    yield return Frame("Ranger");
    r.turn=2;r.bhp=(r.bmax*3)/4;previewMouse=new Vector2(570,590);yield return Frame("Deadeye");
    previewMouse=new Vector2(-1,-1);
    r.energy=6;previewMouse=new Vector2(830,600);yield return Frame("Ultimate");
    previewMouse=new Vector2(750,345);yield return Frame("Defense");
    previewMouse=new Vector2(-1,-1);moveId=2;r.hit=true;strike=t-.11;splash="-30";yield return Frame("Arrow");strike=-5;
    r.mode=2;r.level=1;r.Stock();r.paid=32;r.gold=32;chest=showOdds=true;page=3;yield return Frame("Odds");
    chest=showOdds=false;gear=true;tab=2;selectedSet=5;r.bag[24]=1;yield return Frame("Sets");
    gallery=true;yield return Frame("Roster");Application.Quit();
 }
 IEnumerator Frame(string name){
    yield return null;yield return new WaitForEndOfFrame();
    var pic=ScreenCapture.CaptureScreenshotAsTexture();
    File.WriteAllBytes(Path.Combine(Application.dataPath,"..",name+".png"),pic.EncodeToPNG());Destroy(pic);
 }
}
#endif
















