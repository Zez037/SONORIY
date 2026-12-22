using UnityEngine;

namespace Sonoria
{
    public sealed class SilentEnemy : MonoBehaviour
    {
        public bool boss;
        public int kind;
        public Transform arms;
        public float Health { get; private set; }
        public float Maximum => boss ? 1400 : 100 + 35 * kind;
        public bool Dead => Health <= 0;
        public int Phase => boss ? (Health < Maximum * .32f ? 3 : Health < Maximum * .66f ? 2 : 1) : 1;
        public int element = -1;
        float cooldown, windup, frozen, markedUntil;
        Vector3 attackPoint, home;
        CharacterController body;
        GameSession game;
        Transform warning;
        Renderer warningRenderer;
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();

        void Start()
        {
            Health = Maximum;
            home = transform.position;
            body = GetComponent<CharacterController>();
            game = FindFirstObjectByType<GameSession>();
            warning = transform.Find("Warning");
            warningRenderer = warning.GetComponent<Renderer>();
            warning.gameObject.SetActive(false);
        }

        public void Hit(float damage, int newElement)
        {
            if (Dead || (boss && !game.BossUnlocked)) return;
            if (Time.time > markedUntil) element = -1;
            if (element >= 0 && element != newElement)
            {

                game.Message("Резонанс стихий");
            }
            damage = CombatRules.Damage(damage, element, newElement);
            element = newElement;
            markedUntil = Time.time + 5;
            if (newElement == 1) frozen = boss ? .5f : 2;
            Health = Mathf.Max(0, Health - damage);
            game.Pulse(transform.position + Vector3.up, .7f, game.Colors[newElement]);
            if (Dead)
            {
                game.Defeated(this);
                body.enabled = false;
                gameObject.SetActive(false);
            }
        }

        void Update()
        {
            if (!game || game.Paused || Dead || (boss && !game.BossUnlocked)) return;
            float dt = Time.deltaTime;
            frozen -= dt;
            if (frozen > 0) return;
            body.Move(Vector3.down * (12 * dt));
            Vector3 offset = game.player.transform.position - transform.position;
            offset.y = 0;
            float distance = offset.magnitude;
            if (windup > 0)
            {
                windup -= dt;
                properties.SetColor("_BaseColor", Color.Lerp(Color.red, Color.yellow, windup));
                warningRenderer.SetPropertyBlock(properties);
                arms.localRotation = Quaternion.Euler(-90 * (1 - windup), 0, 0);
                if (windup <= 0)
                {
                    warning.gameObject.SetActive(false);
                    game.Pulse(attackPoint, boss ? 4.5f : 2.4f, new Color(1,.3f,.2f));
                    if (Vector3.Distance(game.player.transform.position, attackPoint) < (boss ? 4.8f : 2.8f))
                        game.TakeDamage(boss ? 26 * Phase : 12 + kind * 5, this);
                    arms.localRotation = Quaternion.identity;
                    cooldown = boss ? 1.65f / Phase : 1.8f;
                }
                return;
            }
            cooldown -= dt;
            if (distance > (boss ? 23 : 15))
            {
                MoveToward(home, dt, 1.5f);
                return;
            }
            if (distance > .1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(offset), dt * 8);
            float range = kind == 2 ? 8 : boss ? 4.5f : 2;
            if (distance > range) MoveToward(game.player.transform.position, dt, boss ? 2.6f : kind == 1 ? 4.3f : 2.8f);
            else if (cooldown <= 0)
            {
                attackPoint = kind == 2 ? game.player.transform.position : transform.position + transform.forward * 1.4f;
                windup = boss ? .95f / Mathf.Sqrt(Phase) : .85f;
                warning.gameObject.SetActive(true);
                warning.position = new Vector3(attackPoint.x, transform.position.y + .05f, attackPoint.z);
            }
        }

        void MoveToward(Vector3 target, float dt, float speed)
        {
            Vector3 direction = target - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .5f) body.Move(direction.normalized * (speed * dt));
        }
    }
}
