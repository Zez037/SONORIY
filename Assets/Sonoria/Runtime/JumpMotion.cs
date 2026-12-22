using System;

namespace Sonoria
{
    public sealed class JumpMotion
    {
        const float Gravity = 23f;
        const float Height = 1.58f;
        float grace, buffer;
        public float Speed { get; private set; }
        public bool Launched { get; private set; }

        public void Reset()
        {
            Speed = -2;
            grace = buffer = 0;
            Launched = false;
        }

        public float Step(float dt, bool grounded, bool pressed)
        {
            grace = grounded && Speed <= 0 ? .1f : Math.Max(0, grace - dt);
            buffer = pressed ? .14f : Math.Max(0, buffer - dt);
            Launched = grace > 0 && buffer > 0;
            if (Launched)
            {
                grace = buffer = 0;
                Speed = (float)Math.Sqrt(2 * Gravity * Height);
            }
            else if (grounded && Speed <= 0)
            {
                Speed = -2;
                return Speed * dt;
            }

            float before = Speed;
            Speed = Math.Max(-34, Speed - Gravity * dt);
            return (before + Speed) * .5f * dt;
        }

        public void HitCeiling() => Speed = Math.Min(0, Speed);
    }
}
