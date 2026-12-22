using UnityEngine;

namespace Sonoria
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public StageInput input;
        public OrbitRig orbit;
        public ScoutPose pose;
        public Footfalls sound;
        CharacterController body;
        readonly JumpMotion jump = new JumpMotion();
        Vector3 velocity, spawn;
        Quaternion startRotation;
        const float Run = 6.35f;

        void Awake()
        {
            spawn = transform.position;
            startRotation = transform.rotation;
            body = GetComponent<CharacterController>();
            jump.Reset();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .067f);
            if (dt <= 0) return;
            Vector3 wish = Quaternion.Euler(0, orbit.Yaw, 0) * new Vector3(input.Move.x, 0, input.Move.y);
            float acceleration = body.isGrounded ? (wish.sqrMagnitude > .001f ? 36 : 46) : 13;
            velocity = Vector3.MoveTowards(velocity, wish * Run, acceleration * dt);
            if (wish.sqrMagnitude > .001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(wish), 1 - Mathf.Exp(-18 * dt));

            float dy = jump.Step(dt, body.isGrounded, input.Jump);
            Vector3 before = transform.position;
            CollisionFlags contacts = body.Move(velocity * dt + Vector3.up * dy);
            if ((contacts & CollisionFlags.Above) != 0) jump.HitCeiling();
            Vector3 actual = transform.position - before;
            actual.y = 0;
            pose.Tick(dt, Mathf.Clamp01(actual.magnitude / (dt * Run)), body.isGrounded, jump.Speed);
            sound.Tick(dt, actual.magnitude, jump.Launched, body.isGrounded);
            if (transform.position.y < -8)
            {
                body.enabled = false;
                transform.SetPositionAndRotation(spawn, startRotation);
                body.enabled = true;
                jump.Reset();
                velocity = Vector3.zero;
                orbit.Recenter();
            }
        }
    }
}
