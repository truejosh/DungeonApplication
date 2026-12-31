using System;
public partial class Run {
    // Same ID order as names. The Knight already has 2 armor in the save.
    public static readonly int[] plating = {0,0,1,3,1, 4,3,9,5,1, 2,1,2,1,5, 1,0,7,1,3, 8,4,4,3};
    public static readonly int[] resist = {1,4,3,0,2, 6,4,1,2,7, 3,8,2,4,1, 1,5,2,7,3, 2,4,1,6};
    public static bool MagicBoss(int k){
        switch(k){case 6:case 9:case 11:case 13:case 18:case 19:case 23:return true;default:return false;}
    }
    public static bool MagicMove(int h,int id){
        switch(h){
        case 1:case 16:case 2:case 4:return id!=0;
        case 0:case 3:case 15:return id==1;
        default:return false;}
    }
    public static int Reduction(int points)=>Math.Min(60,Math.Max(0,points)*3);
    static int Mitigate(int amount,int rating)=>Math.Max(1,(amount*(100-Reduction(rating))+50)/100);
    public bool veteran;
    public int Armor=>armor+plating[hero];
    public int MR=>resist[hero]+(veteran?1:0)+bag[22]*2+bag[25]*2+bag[34]*3+bag[37]*3+bag[39]*2;
    public int ArmorPen=>bag[13]*3+bag[20]*2+bag[28]*3+bag[38]*5;
    public int MagicPen=>bag[16]*2+bag[23]*2+bag[31]*3+bag[33]*4+bag[36]*5;
    public int BossArmor=>Math.Max(0,plating[boss]-ArmorPen);
    public int BossMR=>Math.Max(0,resist[boss]-MagicPen);
    public int DefenseAgainst(int id)=>MagicMove(hero,id)?BossMR:BossArmor;
    public static string DamageType(int h,int id)=>MagicMove(h,id)?"Magic":"Physical";
}




