using System;
using System.Numerics;
using Sonoria;
using Sonoria.Editor;

static class Controls
{
    static int checks;
    static void Check(bool condition, string test)
    {
        if (!condition) throw new Exception(test);
        checks++;
    }

    static void Screen(float w, float h)
    {
        var r = new TouchRouter();
        r.Resize(w,h);
        var origin = r.Center;
        var camera = new Vector2(.8f*w,.75f*h);
        float radius = r.JumpSize * .5f;
        Check(r.JumpCenter.X + radius < w && r.JumpCenter.Y - radius > 0, "safe area");
        r.Down(0,origin);
        r.Drag(0,origin + Vector2.One);
        Check(r.Move == Vector2.Zero, "dead zone");
        r.Down(5,camera);
        r.Down(3,r.JumpCenter);
        r.Drag(0,new Vector2(w,h));
        r.Drag(5,camera - new Vector2(h/2,0));
        Check(r.JumpPressed && r.JumpHeld && r.MovingStick, "three fingers");
        Check(Math.Abs(r.Move.Length() - 1) < .00001f, "diagonal speed");
        Check(Math.Abs(r.Turn.X + 76) < .001f, "camera across center");
        r.BeginFrame();
        Check(r.JumpHeld && !r.JumpPressed && r.Turn == Vector2.Zero, "no repeated jump or turn");
        r.Down(11,origin);
        r.Drag(11,new Vector2(0,0));
        Check(r.Move.X > 0 && r.Move.Y > 0, "stick capture");
        r.Up(0);
        Check(!r.MovingStick && r.Move == Vector2.Zero && r.JumpHeld, "independent release");
        r.Drag(5,r.JumpCenter);
        Check(!r.JumpPressed && r.Turn.Y < 0, "drag over jump");
        r.Clear();
        r.Drag(5,camera);
        Check(r.Turn == Vector2.Zero && !r.JumpHeld, "pause");
        r.Down(1,new Vector2(1,1));
        r.Drag(1,new Vector2(1,h/2));
        Check(r.Move.Y == 1 && r.Move.X == 0, "edge start");
        r.Resize(w-12,h);
        Check(r.Move == Vector2.Zero && !r.MovingStick, "resize");
    }

    static void Motion(int fps)
    {
        float dt = 1f / fps;
        var jump = new JumpMotion();
        jump.Reset();
        float height = 0, peak = 0;
        int launches = 0;
        for (int i = 0; i < fps; i++)
        {
            height += jump.Step(dt,height <= 0, i == 0 || i == fps/4);
            if (jump.Launched) launches++;
            peak = Math.Max(peak, height);
            height = Math.Max(0, height);
        }
        Check(Math.Abs(peak - 1.58f) < .005f && height == 0, "height and landing");
        Check(launches == 1, "no midair jump");
        jump.Reset();
        jump.Step(dt,true,false);
        jump.Step(dt,false,true);
        Check(jump.Launched, "coyote time");
        jump.HitCeiling();
        Check(jump.Speed <= 0, "ceiling");
        jump.Reset();
        jump.Step(dt,false,true);
        jump.Step(dt,true,false);
        Check(jump.Launched, "buffered jump");
        jump.Reset();
        jump.Step(dt,true,false);
        for(int i = 0; i < fps; i++) jump.Step(dt,false,false);
        jump.Step(dt,false,true);
        Check(!jump.Launched, "expired coyote time");
        Console.WriteLine($"{fps} Hz: {peak:F4} m");
    }

    public static void Main()
    {
        for(int current=0;current<4;current++)
        {
            Check(CombatRules.Damage(20,-1,current)==20,"first elemental hit");
            Check(CombatRules.Damage(20,current,current)==20,"same element");
            for(int previous=0;previous<4;previous++)
                if(previous!=current)Check(Math.Abs(CombatRules.Damage(20,previous,current)-33)<.0001f,"reaction");
        }
        Check(!CombatRules.BossUnlocked(7,5),"kills gate");
        Check(!CombatRules.BossUnlocked(3,6),"beacons gate");
        Check(CombatRules.BossUnlocked(7,6),"boss unlocked");
        bool invalidDamage=false;
        try {CombatRules.Damage(float.NaN,0,1);}catch(ArgumentOutOfRangeException){invalidDamage=true;}
        Check(invalidDamage,"reject invalid damage");
        Screen(1280,720); Screen(2300,1080); Screen(1024,768); Screen(800,360);
        Motion(30); Motion(60); Motion(90); Motion(120);
        foreach (Cue cue in Enum.GetValues<Cue>())
        {
            byte[] wav = MovementSound.Render(cue);
            Check(BitConverter.ToInt32(wav,4) == wav.Length-8 && BitConverter.ToInt32(wav,40) == wav.Length-44,
                "WAV size");
            Check(BitConverter.ToInt32(wav,24) == 24000 && BitConverter.ToInt16(wav,34) == 16, "PCM format");
            int peak = 0;
            for (int i=44; i<wav.Length; i+=2) peak = Math.Max(peak, Math.Abs((int)BitConverter.ToInt16(wav,i)));
            Check(peak > 2000 && peak < 32767, "PCM signal");
            Check(BitConverter.ToInt16(wav,44)==0 && BitConverter.ToInt16(wav,wav.Length-2)==0, "PCM tails");
        }
        Console.WriteLine($"PASS: {checks}");
    }
}
