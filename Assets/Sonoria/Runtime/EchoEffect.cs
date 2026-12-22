using UnityEngine;
namespace Sonoria
{
    public sealed class EchoEffect : MonoBehaviour
    {
        public float radius = 1;
        float age;
        void Update()
        {
            age += Time.deltaTime;
            transform.localScale = new Vector3(1, .08f, 1) * (radius * 2 * Mathf.Clamp01(age / .35f));
            if (age > .38f) Destroy(gameObject);
        }
    }
}
