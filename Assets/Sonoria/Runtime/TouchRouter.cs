using System;
using System.Numerics;

namespace Sonoria
{
    // All positions are in safe-area pixels, measured from the bottom left.
    public sealed class TouchRouter
    {
        const int None = int.MinValue;
        int stick = None, look = None, jump = None;
        Vector2 previousLook, idleCenter;
        float width, height, scale;
        public Vector2 Center { get; private set; }
        public Vector2 Knob { get; private set; }
        public Vector2 JumpCenter { get; private set; }
        public Vector2 Move { get; private set; }
        public Vector2 Turn { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld => jump != None;
        public bool MovingStick => stick != None;
        public float BaseSize => 201 * scale;
        public float KnobSize => 88 * scale;
        public float JumpSize => 144 * scale;

        public void Resize(float w, float h)
        {
            width = Math.Max(w, 1);
            height = Math.Max(h, 1);
            scale = Math.Min(width / 1140, height / 720);
            idleCenter = new Vector2(173, 154) * scale;
            JumpCenter = new Vector2(width - 143 * scale, 148 * scale);
            Clear();
        }

        public void BeginFrame()
        {
            Turn = Vector2.Zero;
            JumpPressed = false;
        }

        public void Clear()
        {
            stick = look = jump = None;
            Center = Knob = idleCenter;
            Move = Vector2.Zero;
            BeginFrame();
        }

        public void Down(int id, Vector2 p)
        {
            Up(id);
            if (p.X < 0 || p.Y < 0 || p.X > width || p.Y > height) return;
            if (Vector2.Distance(p, JumpCenter) <= JumpSize * .54f)
            {
                if (jump == None)
                {
                    jump = id;
                    JumpPressed = true;
                }
                return;
            }

            if (p.X < width * .5f)
            {
                if (stick != None) return;
                stick = id;
                float margin = BaseSize * .5f;
                Center = Vector2.Clamp(p, new Vector2(margin), new Vector2(width * .5f - margin, height - margin));
                // Keep movement relative to the finger even near a screen edge.
                origin = p;
                Knob = Center;
            }
            else if (look == None)
            {
                look = id;
                previousLook = p;
            }
        }

        Vector2 origin;
        public void Drag(int id, Vector2 p)
        {
            if (id == stick)
            {
                Vector2 delta = (p - origin) / (76 * scale);
                float length = delta.Length();
                Vector2 axis = delta / Math.Max(1f, length);
                Knob = Center + axis * (70 * scale);
                const float dead = .115f;
                Move = length <= dead ? Vector2.Zero :
                    delta / length * ((Math.Min(length, 1) - dead) / (1 - dead));
            }
            else if (id == look)
            {
                Turn += (p - previousLook) * (152f / height);
                previousLook = p;
            }
        }

        public void Up(int id)
        {
            if (id == stick)
            {
                stick = None;
                Center = Knob = idleCenter;
                Move = Vector2.Zero;
            }
            if (id == look) look = None;
            if (id == jump) jump = None;
        }
    }
}
