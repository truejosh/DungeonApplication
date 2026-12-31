using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

partial class Game {
 enum Keys {None=0,D1=49,D2=50,A=97,B=98,D=100,F=102,I=105,G=103,L=108,M=109,O=111,P=112,R=114,S=115,T=116,U=117,Enter=13,Escape=27,Left=276,Right=275}
 readonly List<(Rect area,Action go,Keys key)> buttons=new List<(Rect,Action,Keys)>();
 Vector2 mouse;
 Font titleFont,bodyFont;
 GUIStyle style;
 AudioSource fx,score;
 readonly Dictionary<string, AudioClip> sounds=new Dictionary<string,AudioClip>();
 readonly Dictionary<int,AudioClip> tunes=new Dictionary<int,AudioClip>();
 int playing=-1;
 void Awake(){
    Application.targetFrameRate=60;
    useGUILayout=false;
    r=Run.Load();
    muted=File.Exists(muteFile);
    InitSettings();
    titleFont=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman","Arial"},32);
    bodyFont=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},20);
    fx=gameObject.AddComponent<AudioSource>();
    score=gameObject.AddComponent<AudioSource>();score.loop=true;
    foreach(var clip in Resources.LoadAll<AudioClip>(""))sounds[clip.name]=clip;
 }
 void Play(string id){if(!muted&&effectsOn&&sounds.TryGetValue(id,out var clip))fx.PlayOneShot(clip);}
 void UpdateMusic(){
    int track=menu||r==null||r.mode>2?0:r.mode,key=track+(guitarLead?3:0);
    score.volume=muted?0:volume*.01f;
    if(key==playing)return;
    if(!tunes.TryGetValue(key,out var clip)){
        var bytes=ArcadeMusic.Render(track,100,guitarLead);
        var wave=new float[bytes.Length/2];
        for(int i=0;i<wave.Length;i++)wave[i]=BitConverter.ToInt16(bytes,i*2)/32768f;
        clip=AudioClip.Create("Duskvault "+key,wave.Length,1,24000,false);
        clip.SetData(wave,0);tunes[key]=clip;
    }
    playing=key;score.clip=clip;score.Play();
 }
 void Close(){
 #if UNITY_EDITOR
 UnityEditor.EditorApplication.isPlaying=false;
 #else
 Application.Quit();
 #endif
 }
 bool Link(int x,int y,int w,int h,Action f,Keys key=Keys.None){
    var rect=new Rect(x,y,w,h);buttons.Add((rect,f,key));return rect.Contains(mouse);
 }
 void OnGUI(){
    var ev=Event.current;
    float z=Mathf.Min(Screen.width/1152f,Screen.height/720f);
    if(z<=0)return;
    var offset=new Vector2((Screen.width-1152*z)/2,(Screen.height-720*z)/2);
    mouse=(ev.mousePosition-offset)/z;
#if DUSKVAULT_PREVIEW
    mouse=previewMouse;
#endif
    if(ev.type==EventType.MouseDown&&ev.button==0||ev.type==EventType.KeyDown&&ev.keyCode!=KeyCode.None){
      var key=ev.keyCode==KeyCode.KeypadEnter?Keys.Enter:(Keys)ev.keyCode;
      for(int i=0;i<buttons.Count;i++){
         var b=buttons[i];
         if(ev.type==EventType.MouseDown?b.area.Contains(mouse):key!=Keys.None&&b.key==key){
           ev.Use();buttons.Clear();b.go();return;
         }
      }
    }
    if(ev.type!=EventType.Repaint)return;
    if(style==null)style=new GUIStyle{wordWrap=true,fontStyle=FontStyle.Bold,clipping=TextClipping.Clip};
    t=Time.realtimeSinceStartupAsDouble;buttons.Clear();
    var matrix=GUI.matrix;
    GUI.matrix=Matrix4x4.TRS(new Vector3(offset.x,offset.y,0),Quaternion.identity,new Vector3(z,z,1));
    g=new Pixels{sx=1,sy=1,clip=new Rect(0,0,1152,720)};
#if DUSKVAULT_PREVIEW
    if(gallery)Gallery();else
#endif
    Draw();GUI.matrix=matrix;
 }
 struct Pixels{
    public int x,y,sx,sy;public Rect clip;
    public Pixels Save()=>this;
    public void Restore(Pixels previous){this=previous;}
    public void TranslateTransform(int dx,int dy){x+=dx*sx;y+=dy*sy;}
    public void ScaleTransform(int dx,int dy){sx*=dx;sy*=dy;}
    public void SetClip(Rect rect){clip=rect;}
 }
 Pixels g;
 static Color C(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
 static void Fill(Rect rect,Color color){GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,0);}
 void R(int x,int y,int w,int h,int color){
    int left=g.x+x*g.sx,top=g.y+y*g.sy;w*=g.sx;h*=g.sy;
    if(w<0){left+=w;w=-w;}
    float a=Mathf.Max(left,g.clip.xMin),b=Mathf.Max(top,g.clip.yMin);
    float width=Mathf.Min(left+w,g.clip.xMax)-a,height=Mathf.Min(top+h,g.clip.yMax)-b;
    if(width>0&&height>0)Fill(new Rect(a,b,width,height),C(color));
 }
 void D(int x,int y,int s,int c){for(int j=1-s;j<s;j++){int d=s-Math.Abs(j);R(x-d,y+j,d*2,1,c);}}
 void T(string str,int x,int y,int w,int h,int size,int color=white,bool center=true,bool serif=false){
    if(string.IsNullOrEmpty(str))return;
    style.font=serif?titleFont:bodyFont;style.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
    style.normal.textColor=QualitySettings.activeColorSpace==ColorSpace.Linear?C(color).gamma:C(color);style.fontSize=size;
    var content=new GUIContent(str);
    while(style.fontSize>11&&style.CalcHeight(content,w)>h+1)style.fontSize--;
    GUI.Label(new Rect(x,y,w,h),content,style);
 }
}








