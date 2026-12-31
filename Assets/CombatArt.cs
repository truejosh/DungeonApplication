using System;
partial class Game {
    int moveId;
    static bool Ranged(int hero)=>hero==1||hero==15||hero==16;
    bool Released=>motion&&!menu&&r!=null&&r.hero==15&&r.hit&&t-strike<.38;
    void Projectile(double dt){
        if(dt>.28)return;
        double p=Math.Max(0,Math.Min(1,dt/.27));
        int color=hue[r.hero];
        if(r.hero==15){
            int x=519+(int)(244*p),y=358-(int)(25*p+38*p*(1-p));
            int accent=moveId==2?gold:moveId==1?iceArrow:color;
            for(int i=0;i<(moveId==2?9:4);i++)R(x-86-i*10,y+2+i*2,8,4,i%2==0?accent:ink);
            R(x-80,y-4,80,8,ink);R(x-78,y-2,78,4,white);
            for(int i=0;i<3;i++){R(x-79-i*5,y-4-i*4,13,5,accent);R(x-79-i*5,y+i*4,13,5,accent);}
            D(x,y,moveId==2?19:12,accent);D(x+3,y,7,white);
            if(moveId==2){R(x-55,y-11,32,4,gold);R(x-55,y+7,32,4,gold);}
        }else{
            for(int i=9;i>=0;i--){
                double q=Math.Max(0,p-i*.032);
                int x=465+(int)(300*q),y=274+(int)(64*q-64*Math.Sin(q*Math.PI));
                int size=(moveId==2?25:17)-i;
                D(x,y,size,i%2==0?color:shade(color,70));
                if(i==0){D(x,y,size/2,white);if(r.hero==16){R(x-31,y-3,62,6,white);R(x-3,y-31,6,62,white);}}
            }
        }
    }
    const int iceArrow=0x85edff;
    void Finisher(double dt){
        if(dt>.45)return;
        double p=dt/.45;
        int col=hue[r.hero],size=(int)(15*(1-p))+2;
        for(int i=0;i<8;i++){
            double a=i*Math.PI/4+p;
            int dx=(int)(Math.Cos(a)*105),dy=(int)(Math.Sin(a)*84);
            switch(r.hero){
                case 0: D(376+dx,337+dy,size,col);break;
                case 1: D(776+(int)(dx*p),330+(int)(dy*p),size,i%2==0?gold:col);break;
                case 2: D(746-(int)(p*339)+dx/3,330+dy/2-(int)(59*Math.Sin(p*3)),size,red);break;
                case 3: R(660+i*31,455-(int)(87*(1-p)*(i%3+1)/3),19,(int)(87*(1-p)*(i%3+1)/3),col);break;
                case 4: D(776+dx,330+dy,size,i%2==0?gold:mint);D(776+dx,330+dy,4,ink);break;
                case 15: D(776+(int)(dx*(1-p)),335+(int)(dy*(1-p)),size/2,gold);break;
                case 16: R(376+dx-3,337+dy-size,6,size*2,mint);R(376+dx-size,334+dy,size*2,6,mint);break;
            }
        }
    }
}
