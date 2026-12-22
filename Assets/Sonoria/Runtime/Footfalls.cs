using UnityEngine;

namespace Sonoria
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class Footfalls : MonoBehaviour
    {
        public AudioClip step, leap, land;
        AudioSource speaker;
        float travel, airborne;
        bool alternate;

        void Awake() => speaker = GetComponent<AudioSource>();

        public void Tick(float dt, float meters, bool launched, bool grounded)
        {
            if (launched)
            {
                speaker.pitch = 1;
                speaker.PlayOneShot(leap, .49f);
            }
            if (!grounded)
            {
                airborne += dt;
                travel = 0;
                return;
            }
            if (airborne > .16f)
            {
                speaker.pitch = 1;
                speaker.PlayOneShot(land, .62f);
            }
            airborne = 0;
            travel += meters;
            if (travel < Mathf.Lerp(.85f, 1.41f, meters / (.001f + dt * 6.35f))) return;
            travel = 0;
            alternate = !alternate;
            speaker.pitch = alternate ? .95f : 1.04f;
            speaker.PlayOneShot(step, .32f);
        }
    }
}
