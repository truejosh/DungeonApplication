using System;


using System.Collections.Generic;
partial class Game
{
    const int ink = 0x0c0c19, gold = 0xf6c574, white = 0xffefd2, dim = 0xb2aec1, mint = 0x74e4c4, red = 0xff8176;
    static int[] hue = { 0x74c5eb, 0xa78afb, 0xf05470, 0xe99a45, 0x56dac3, 0x94d650, 0xe48940, 0x859ada, 0x57e4ef, 0x66efa9, 0xd073fb, 0xff5a32, 0xf3bd55, 0xfe7185, 0xd6c6fa, 0x89dc74, 0xffaeeb,0x9e80f6,0xf167bb,0xc7dd62,0x54d69b,0x65aaff,0xe8754a,0xbad7fa };
    int shade(int c, int p) { return (((c >> 16) * p / 100) << 16) + ((((c >> 8) & 255) * p / 100) << 8) + (c & 255) * p / 100; }
    double t;
    void Sprite(int k, int x, int y, int scale, bool flip = false)
    {
        bool boss=Run.IsBoss(k);
        var old = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(flip ? -scale : scale, scale);
        int a = boss?BossTint(k):hue[k], b = shade(a, 55), c = shade(a, 29), l = 0xffedb1, s = 0xb9c7db;
        int bob = (int)Math.Round(Math.Sin(t * 3 + k));
        for (int i = -1; i <= 1; i += 2) { int j = i < 0 ? -7 : 2; R(j, -8, 5, 8, ink); R(j, -8, 4, 6, c); R(j, -3, 5, 2, b); R(j, -3, 3, 1, a); }
        g.TranslateTransform(0, bob);
        if (k == 2 || k == 10 || k == 14) for (int i = 0; i < 10; i++) { R(-16 + i, -23 + i + bob, 2, 10 + i / 2, c); R(-16 + i, -23 + i + bob, 2, 2, a); R(-16 + i, -14 + i + bob, 1, 4, b); }
        int w = !boss?6:k==5||k==6||k==17||k==20?10:k==10||k==12||k==18||k==23?6:8;
        R(-w, -16, w * 2, 10, ink); R(-w + 1, -16, 2 * w - 2, 9, c); R(-w + 3, -16, w, 8, b); R(1, -15, 3, 7, a);
        R(-w, -9, w * 2, 2, ink); R(0, -10, 4, 3, gold); R(1, -9, 2, 1, c);
        for (int i = -1; i <= 1; i += 2)
        {
            int j = i < 0 ? -w - 3 : w - 1;
            R(j, -16, 5, 8, ink); R(j, -16, 4, 6, b); R(j, -16, 4, 2, a); R(j, -11, 3, 2, l);
        }
        R(-7, -26, 14, 12, ink); R(-5, -28, 10, 3, ink); R(-6, -25, 12, 9, c); R(-5, -26, 10, 3, b); R(-4, -22, 11, 5, ink);
        if(boss){Guardian(k,a,b,c,bob);g.Restore(old);return;}
        if (k == 15) { R(-7, -25, 14, 4, b); R(-5, -27, 9, 3, a); R(-7, -18, 14, 3, b); R(-9, -17, 6, 2, a); D(-4, -26, 2, gold); }
        else if (k == 16) { for (int i = -2; i <= 2; i++) D(3 * i, -26 - Math.Abs(i), 2, i % 2 == 0 ? gold : a); D(0, -24, 2, white); }
        else if (k == 0 || k == 7 || k == 14)
        {
            R(-6, -25, 12, 4, s); R(-4, -27, 8, 2, white); R(-6, -24, 4, 8, 0x566482); R(-4, -19, 10, 4, s);
            for (int i = 0; i < 3; i++) R(i * 2, -18, 1, 3, ink);
            R(0, -27, 2, 6, gold);
            if (k == 0) { R(-4, -31, 6, 4, a); R(-9, -30, 6, 3, b); R(-10, -29, 3, 5, a); }
            else for (int i = -2; i <= 2; i++) { R(i * 3, -30 + Math.Abs(i), 2, 5, a); R(i * 3, -31 + Math.Abs(i), 1, 2, l); }
        }
        else if (k == 1 || k == 13)
        {
            for (int i = 0; i < 10; i++) { R(-6 + i / 2 - i / 3, -23 - i, 13 - i, 2, b); R(4 - i, -23 - i, 3, 2, a); }
            R(-10, -24, 20, 3, c); R(-7, -24, 15, 1, gold); D(1, -26, 2, l);
        }
        else if (k == 4)
        {
            for (int i = -1; i <= 1; i += 2) { R(i * 5 - 3, -29, 6, 7, i > 0 ? red : a); R(i * 8 - 2, -28, 4, 3, i > 0 ? red : b); D(i * 10, -24, 2, gold); }
            R(-4, -22, 11, 6, white); R(-1, -21, 2, 2, ink); R(5, -21, 2, 2, ink); R(2, -19, 3, 2, red);
        }
        else if (k == 3 || k == 6)
        {
            R(-5, -26, 11, 5, 0x8c4530); R(-6, -24, 13, 2, gold);
            for (int i = -4; i <= 6; i++) { R(i, -18, 1, 10 - Math.Abs(i - 1), i % 2 == 0 ? b : a); }
            R(0, -19, 4, 2, l);
        }
        else if (k == 12) { R(-9, -24, 19, 2, gold); R(-5, -28, 10, 4, b); R(-3, -18, 10, 4, a); }
        else if (k == 9) { for (int i = -1; i <= 1; i += 2) { D(i * 9, -22 + bob, 5, b); R(i * 9 - 1, -23 + bob, 3, 2, l); } D(0, -26, 4, a); }
        else
        {
            for (int i = -1; i <= 1; i += 2)
            {
                for (int j = 0; j < 6; j++) R(i * (5 + j / 2) - 1, -24 - j, 3, j < 3 ? 4 : 2, j < 4 ? a : l);
                if (k == 5 || k == 8 || k == 11) { R(i * 9, -24, 2, 6, b); D(i * 10, -26, 3, a); R(i * 11, -30, 1, 5, l); }
            }
            R(-4, -25, 9, 3, b); D(1, -24, 2, a); R(-2, -17, 8, 2, b); R(0, -17, 1, 2, l); R(5, -17, 1, 2, l);
        }
        if (k != 4) { int blink = Math.Sin(2 * t + k) > .984 ? 1 : 2; R(-2, -21, 3, blink, k == 2 ? red : l); R(4, -21, 2, blink, l); }
        if (k == 15) { for (int i = -9; i <= 9; i++) { R(15 - Math.Abs(i) / 2, -13 + i, 2, 1, gold); R(11, -13 + i, 1, 1, s); } if(!Released||scale!=8){R(7, -13, 11, 1, white); D(18, -13, 2, a);} }
        else if (k == 0 || k == 14 || k == 8)
        {
            R(11, -25, 3, 15, s); R(12, -27, 1, 16, white); R(11, -21, 1, 10, a); R(9, -13, 7, 2, gold); R(12, -11, 1, 4, b);
            D(-6, -11, 7, ink); D(-6, -11, 6, gold); D(-6, -11, 5, c); D(-6, -11, 3, a); D(-6, -11, 1, l);
        }
        else if (k == 3 || k == 12) { R(11, -20, 2, 14, 0x925036); R(8, -22, 8, 6, s); R(9, -22, 6, 2, l); R(10, -20, 4, 3, b); if (k == 12) R(13, -20, 6, 2, gold); }
        else if (k == 6) { R(6, -16, 9, 11, 0x763427); R(8, -16, 4, 11, a); R(6, -15, 9, 2, s); R(6, -8, 9, 2, s); }
        else if (k == 7) { for (int j = 0; j < 4; j++) { D(-10 + j * 2, -10 - j * 3, 4, s); D(-10 + j * 2, -10 - j * 3, 2, b); } D(10, -11, 5, a); }
        else
        {
            if (k == 1 || k == 13) { R(11, -21, 2, 16, 0xa36041); R(10, -21, 4, 2, l); }
            D(12, -23 + bob, 4, b); D(12, -24 + bob, 3, a); D(12, -24 + bob, 1, white);
            for (int j = 0; j < 4; j++) R(9 + j * 2, -24 - (int)(t * 8 + j * 3) % 8, 1, 1, a);
        }
        g.Restore(old);
    }
    void Scene()
    {
        var old = g.Save(); g.ScaleTransform(3, 3);
        for(int j=0;j<240;j++)R(0,j,384,1,((19+j*94/240)<<16)|((15+j*50/240)<<8)|(40+j*64/240));
        Random q = new Random(123);
        for (int i = 0; i < 150; i++) R(q.Next(384), q.Next(138), 1, 1, i % 5 == 0 ? gold : 0x927da5);
        if (!menu || screen == 0) for (int i = 28; i >= 0; i -= 1) { int w = (int)Math.Sqrt(28 * 28 - i * i); R(192 - w, 83 - i, w * 2, 2 * i + 1, 0xf0bd97); }
        for (int i = 0; i < 3; i++) for (int x = 0; x < 384; x++)
        {
            int h = (int)(21 * Math.Abs(Math.Sin(x * .05 + i * 3)) + 14 * Math.Sin(x * .1 + i) + q.Next(4));
            R(x, 123 + i * 13 - h, 1, 90, new[] { 0x624364, 0x412f55, 0x28203d }[i]);
        }
        for (int j = 0; j < 5; j++)
        {
            int x = 156 + j * 16, y = 100 + q.Next(28); R(x, y, 10, 56, 0x2d2343);
            for (int i = 0; i < 8; i++) R(x + 5 - i, y - 16 + 2 * i, 1 + i * 2, 2, 0x241c37);
            R(x + 4, y + 3, 2, 5, gold);
        }
        for (int i = 0; i < 12; i++) { int w = 40 + i * 5; R(0, 0, w, 159, ink); R(384 - w, 0, w, 159, ink); if (i == 11) break; }
        for (int i = 0; i < 40; i++) { int w = 192 - (int)Math.Sqrt(97 * 97 - (39 - i) * (39 - i) * 5); R(0, i, w, 1, ink); R(384 - w, i, w, 1, ink); }
        for (int side = 0; side < 2; side++)
        {
            int x = side * 292;
            for (int j = 0; j < 16; j++) for (int i = 0; i < 5; i++) R(x + 20 * i - 10 * (j % 2), 10 * j, 19, 9, q.Next(2) == 0 ? 0x211b33 : 0x1c182e);
            x = side == 0 ? 78 : 284;
            for (int j = 0; j < 12; j++) { R(x, j * 14, 22, 13, 0x38304c); R(x + 3, j * 14, 13, 13, 0x251e37); R(x, j * 14, 22, 1, 0x51405e); }
            for (int j = 0; j < 3; j++) R(x - 5 + j * 2, 145 - j * 4, 32 - 4 * j, 4, 0x43344e);
            x = side == 0 ? 50 : 334;
            R(x - 2, 98, 4, 18, ink); R(x - 6, 98, 12, 4, 0x88604b);
            for (int i = 0; i < 6; i++) { int h = 7 + (int)(5 * Math.Sin(i + t * 8)); R(x - 6 + i * 2, 98 - h, 2, h, 0xe95632); R(x - 4 + i, 95 - h / 2, 2, h / 2 + 3, gold); }
            for (int i = 0; i < 12; i++) R(x + q.Next(-7, 8), 91 - (int)(i * 3 + t * 9) % 30, 1, 1, gold);
        }
        R(0, 150, 384, 90, ink);
        for (int j = 0; j < 9; j++) for (int i = 0; i < 14; i++) { int x = i * 32 - j % 2 * 16; R(x, 151 + j * 10, 31, 9, q.Next(2) == 0 ? 0x282137 : 0x312740); R(x, 151 + j * 10, 31, 1, 0x493951); }
        g.Restore(old);
    }
}








