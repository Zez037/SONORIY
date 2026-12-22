using UnityEngine;
using UnityEngine.Rendering;

namespace Sonoria
{
    [DefaultExecutionOrder(-200)]
    public sealed class OrbitRig : MonoBehaviour
    {
        public StageInput input;
        public Transform target;
        public float Yaw { get; private set; }
        const float Range = 4.7f;
        float pitch, distance, lastY;
        Renderer[] model;
        ShadowCastingMode[] shadows;
        bool hidden;

        void Awake()
        {
            model = target.GetComponentsInChildren<Renderer>();
            shadows = new ShadowCastingMode[model.Length];
            for (int i = 0; i < model.Length; i++) shadows[i] = model[i].shadowCastingMode;
        }

        void OnEnable() => Recenter();

        public void Recenter()
        {
            Yaw = target.eulerAngles.y;
            pitch = 13f;
            distance = Range;
            lastY = target.position.y;
            Place(0);
        }

        void Update()
        {
            Yaw = Mathf.Repeat(Yaw + input.Turn.x, 360);
            pitch = Mathf.Clamp(pitch - input.Turn.y * .72f, -24, 68);
        }

        void LateUpdate() => Place(Time.deltaTime);

        void Place(float dt)
        {
            Vector3 p = target.position;
            lastY = Mathf.MoveTowards(Mathf.Lerp(lastY, p.y, 1 - Mathf.Exp(-13 * dt)), p.y, dt * .6f);
            p.y = Mathf.Clamp(lastY - p.y, -.34f, .34f) + p.y + 1.35f;
            Quaternion rotation = Quaternion.Euler(pitch, Yaw, 0);
            Vector3 back = rotation * Vector3.back;
            float allowed = Range;
            if (Physics.SphereCast(p, .19f, back, out RaycastHit hit, Range,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                allowed = Mathf.Max(.05f, hit.distance - .045f);

            distance = Mathf.Min(allowed, Mathf.Lerp(distance, Range, 1 - Mathf.Exp(-8 * dt)));
            transform.SetPositionAndRotation(p + back * distance, rotation);
            bool close = distance < (hidden ? .77f : .61f);
            if (close != hidden)
            {
                hidden = close;
                for (int i = 0; i < model.Length; i++)
                    model[i].shadowCastingMode = hidden ? ShadowCastingMode.ShadowsOnly : shadows[i];
            }
        }
    }
}
