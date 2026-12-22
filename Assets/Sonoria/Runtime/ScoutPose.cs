using UnityEngine;

namespace Sonoria
{
    // ВРЕМЕННО. Процедурный манекен для проверки управления до этапа 3.
    public sealed class ScoutPose : MonoBehaviour
    {
        public Transform torso, head, scarf, tail;
        public Transform[] thighs, shins, arms, elbows;
        float stride, clock, pace, air;

        public void Tick(float dt, float speed, bool grounded, float verticalSpeed)
        {
            clock += dt;
            pace = Mathf.MoveTowards(pace, speed, dt * 7);
            air = Mathf.MoveTowards(air, grounded ? 0 : 1, dt * 9);
            stride += dt * (6 + 8 * pace);
            float cycle = Mathf.Sin(stride);
            float run = pace * (1 - air);
            float sway = Mathf.Sin(clock * 2.7f);
            float rise = Mathf.Clamp(verticalSpeed * .12f, -1, 1);

            transform.localPosition = Vector3.up * (.87f + .009f * sway + run * (.085f * cycle * cycle - .037f));
            torso.localRotation = Quaternion.Euler(9 * run + 6 * air, -9 * cycle * run, 0);
            head.localRotation = Quaternion.Euler(-6 * run + sway * 1.3f, 7 * cycle * run, 0);
            scarf.localRotation = Quaternion.Euler(24 + 43 * pace + 9 * air + 4 * sway, 0, -18);
            tail.localRotation = Quaternion.Euler(9 + 12 * Mathf.Sin(6 * clock) + 11 * run * cycle, 0, 6 * sway);

            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1 : 1;
                float wave = cycle * side;
                float lift = Mathf.Max(0, -Mathf.Cos(stride) * side);
                thighs[i].localRotation = Quaternion.Euler(42 * run * wave - 11 * run - air * (32 + side * 25), 0, side * 5);
                shins[i].localRotation = Quaternion.Euler(4 + run * (14 + 51 * lift) + air * (48 + 15 * rise), 0, 0);
                arms[i].localRotation = Quaternion.Euler(-36 * run * wave + 15 * run + air * (15 - 18 * side), 0,
                    side * (11 + 2 * sway + 41 * air));
                elbows[i].localRotation = Quaternion.Euler(-12 - 47 * run - 14 * air, 0, 0);
            }
        }
    }
}
