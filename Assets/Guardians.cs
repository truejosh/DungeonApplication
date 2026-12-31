using System;
partial class Game {
 int BossTint(int k){
    switch(k){
      case 5:return 0xbb87ee; case 6:return 0xff963c; case 7:return 0x51c577;
      case 10:return 0x4ad59c; case 12:return 0xc2abc9; case 13:return 0xb2cf55;
      case 14:return 0x6bacc2; case 20:return 0xc7984a; case 21:return 0x698cd7;
      default:return hue[k];
    }
 }
 // Coordinates share the hero's grid. Positive X points toward the opponent.
 void Guardian(int k,int a,int b,int c,int bob){
   const int bone=0xffe4ad,steel=0xadbcd6,ice=0x83eeff,wood=0x8e472d,fire=0xff6829,acid=0x9aff49,pink=0xff66b5;
   int eye=k==5?pink:k==7||k==17||k==19?red:k==20?acid:k==14||k==23?ice:bone;
   void Pair(int x,int y,int w,int h,int color){R(-x-w,y,w,h,color);R(x,y,w,h,color);}
   void Gem(int x,int y,int size,int color){D(x,y,size,ink);D(x,y,size-1,color);D(x,y,1,white);}
   void Flame(int x,int y){
     D(x,y,5,0xbd3420);D(x,y-1,4,fire);R(x-2,y-7-bob,2,5+bob,fire);R(x+1,y-5,2,4,gold);
     D(x,y,2,bone);if(y>-20)R(x+2,y-9+bob,1,2,gold);
   }
   void Horns(int color){
     Pair(8,-26,7,4,ink);Pair(12,-30,4,7,ink);Pair(14,-32,2,4,ink);
     Pair(9,-25,6,2,color);Pair(13,-29,2,5,color);Pair(14,-31,1,4,white);
   }
   void Ears(int color){
     for(int j=0;j<6;j++){Pair(6+j,-26-j,3,6-j,ink);Pair(6+j,-25-j,2,5-j,color);}
   }
   void Gun(int color){
     R(6,-14,12,7,ink);R(8,-13,9,5,color);R(10,-12,7,3,c);R(13,-13,2,5,gold);
     R(16,-13,2,2,steel);R(16,-10,2,2,steel);
   }
   // Broad stepped silhouette, inset visor and oversized blinking eyes.
   R(-10,-27,20,13,ink);R(-8,-29,16,16,ink);R(-6,-30,12,2,ink);
   R(-9,-26,18,11,c);R(-7,-28,14,5,b);R(-6,-27,12,3,a);R(-7,-25,15,9,b);
   R(-6,-23,16,6,ink);R(-8,-22,3,6,c);R(-5,-17,13,2,a);
   switch(k){
     case 5: // stitched coat, spiked hair and butcher's blade
       R(-8,-14,16,6,steel);R(-6,-14,5,5,white);R(3,-14,4,4,white);R(-2,-13,3,3,b);
       R(-8,-29,16,4,ink);for(int j=-6;j<=6;j+=4)R(j,-32+Math.Abs(j)/3,3,5,0x28213e);
       R(-9,-23,3,5,a);R(-5,-24,13,2,a);R(-3,-18,10,3,ink);
       for(int j=-2;j<7;j+=2)R(j,-18,1,j==6?2:1,bone);
       R(12,-22,2,16,wood);R(11,-25,7,12,ink);R(12,-24,5,10,steel);R(16,-23,1,9,white);R(13,-23,1,2,ink);
       R(-13,-13,6,6,b);R(-13,-13,6,2,a);break;
     case 6:
       R(-7,-28,14,5,bone);R(-10,-24,5,8,wood);R(-7,-24,15,2,a);
       for(int j=-7;j<=7;j+=2)R(j,-18,2,11-Math.Abs(j),j%4==1?gold:a);
       R(-2,-18,8,2,wood);R(0,-19,4,2,bone);
       R(8,-17,10,13,ink);R(9,-16,8,11,wood);R(11,-16,3,11,a);Pair(0,-8,1,1,gold);
       R(9,-15,8,2,steel);R(9,-8,8,2,steel);break;
     case 7:
       for(int j=0;j<4;j++){D(-13+j,-10-j*4,4,gold);D(-13+j,-10-j*4,2,wood);}
       for(int j=-9;j<=9;j++)R(j,-30+Math.Abs(j),1,3,gold);
       D(0,-30,4,gold);D(0,-30,2,bone);Pair(8,-28,4,3,bone);Pair(7,-23,2,6,gold);
       Gem(0,-12,4,steel);D(12,-12,5,b);D(12,-12,3,a);break;
     case 8:
       R(-9,-28,18,4,0xa92e45);R(-6,-30,12,4,red);R(-2,-33,5,5,red);
       Pair(7,-24,5,3,b);Pair(5,-18,2,4,bone);R(-3,-18,8,2,0x295084);
       R(12,-24,2,18,wood);D(13,-24,5,0x4388ce);D(13,-25,4,ice);R(13,-28,2,6,white);break;
     case 9:
       R(-5,-31,5,4,a);R(-10,-32,7,2,a);D(-11,-30+bob,3,b);
       R(-6,-27,5,2,mint);Pair(10,-15,4,9,b);Pair(10,-12,5,5,a);Pair(11,-12,2,2,mint);
       for(int i=-4;i<=6;i+=3)R(i,-18,1,2,ink);break;
     case 10:
       R(-9,-28,17,5,ink);R(-4,-30,9,4,0x262942);R(-10,-30,3,5,acid);
       R(-16,-31,7,3,ink);R(-17,-30,5,4,ink);R(-7,-19,16,4,c);R(-5,-19,13,1,a);
       for(int i=0;i<7;i++){Pair(8+i,-10-i,3,2,steel);Pair(8+i,-10-i,1,1,white);}break;
     case 11:
       Flame(0,-25);Pair(4,-26,3,2,fire);R(1,-18,2,10,fire);D(2,-13,3,gold);
       Flame(-12,-11);Flame(12,-11);break;
     case 12:
       R(-7,-28,14,5,steel);R(-5,-26,13,3,white);R(-5,-19,13,4,white);
       R(0,-19,4,2,ink);R(-6,-22,8,3,steel);R(-9,-15,12,3,white);
       for(int j=0;j<7;j++)R(-10+j,-14+j,6,2,steel);
       R(12,-26,2,18,gold);R(11,-25,4,9,wood);R(11,-24,4,2,gold);break;
     case 13:
       Ears(bone);R(-10,-25,20,3,b);R(-8,-28,16,4,a);R(-2,-32,4,5,0x776df7);
       Pair(1,-27,6,4,fire);Pair(2,-26,4,2,ice);R(-6,-19,14,4,bone);R(1,-19,2,1,wood);
       R(-7,-15,14,2,red);R(7,-13,11,2,wood);R(15,-14,2,4,gold);break;
     case 14:
       Horns(steel);R(-8,-27,16,4,0x364060);Gem(1,-25,3,ice);
       R(-5,-18,12,4,ink);R(0,-18,4,1,bone);R(12,-30,3,23,steel);
       R(13,-32,2,18,ice);R(11,-26,1,12,white);R(9,-13,9,2,gold);Gem(13,-12,3,ice);break;
     case 17:
       Horns(bone);R(-3,-31,7,7,0x526be1);R(-1,-33,3,8,ice);Pair(10,-14,6,7,b);Pair(10,-14,6,2,a);
       Pair(10,-9,6,3,ink);R(-4,-18,12,4,c);R(-1,-17,6,3,gold);R(0,-17,4,2,ink);break;
     case 18:
       R(-7,-25,15,9,0x688ace);R(-6,-22,15,4,ink);R(-8,-29,16,5,pink);
       R(-10,-26,5,10,a);R(-6,-29,7,2,ice);R(-4,-26,8,3,white);R(0,-17,4,1,pink);
       for(int j=0;j<8;j++)Pair(7+j,-6-j,2,3,b);
       Pair(14,-19,2,7,pink);Pair(13,-18,1,4,white);break;
     case 19:
       Pair(4,-31,2,5,steel);Pair(4,-32,4,3,ice);R(-8,-27,16,4,bone);
       R(-7,-18,17,8,0x602748);R(-6,-11,16,2,bone);
       for(int j=-6;j<10;j+=3){R(j,-18,2,2,bone);R(j,-13,1,3,bone);}
       R(3,-16,12,3,0xad3860);D(15,-15,3,red);Pair(7,-24,2,2,fire);break;
     case 20:
       R(-6,-27,13,4,0xa1c6bc);R(-6,-19,14,5,0x273347);Pair(1,-18,2,6,acid);
       for(int j=0;j<5;j++){Pair(8+j,-9+j,4,4,wood);Pair(8+j,-9+j,3,1,gold);}
       Pair(12,-5,3,5,steel);R(-14,-30,4,19,c);R(-15,-31,13,6,wood);R(-14,-30,12,2,steel);
       Gun(a);break;
     case 21:
       Ears(0x967699);R(-4,-27,8,2,steel);R(-3,-18,12,5,steel);R(0,-18,6,2,ink);
       Pair(3,-16,2,4,bone);Pair(9,-12,5,4,wood);Pair(9,-12,5,1,gold);
       for(int j=0;j<3;j++)Pair(9+2*j,-8,1,3,steel);
       R(-12,-25,3,11,acid);R(-13,-26,5,2,gold);break;
     case 22:
       R(-9,-28,18,5,0x432934);R(-6,-30,8,4,wood);R(-4,-26,12,3,bone);
       R(-7,-19,16,5,0x452634);R(0,-18,6,1,bone);R(-11,-15,21,4,0xb83c31);R(-13,-13,6,7,red);
       Gun(steel);break;
     case 23:
       R(-10,-26,4,15,steel);R(-8,-28,16,5,steel);R(-6,-29,9,3,white);
       D(1,-26,3,ice);D(2,-27,2,b);R(-5,-18,13,3,steel);Gem(0,-11,3,ice);
       R(11,-16,2,11,b);for(int j=-7;j<=7;j++){int x=15-j*j/9;R(x,-21+j,3,1,steel);R(x+2,-21+j,1,1,ice);}break;
   }
   int blink=Math.Sin(2*t+k)>.984?1:2;
   if(k!=12)R(-3,-21,3,blink,eye);R(5,-21,2,blink,eye);
 }
}



