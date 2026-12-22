using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sonoria
{
    public sealed class GameSession : MonoBehaviour
    {
        public PlayerMotor player;
        public GameObject effectPrefab;
        public Transform[] weapons;
        public Transform[] beacons;
        public SilentEnemy[] enemies;
        public readonly string[] Names = { "Сайка", "Мика", "Цугуми", "Рин" };
        public readonly Color[] Colors = { new Color(.7f,.35f,1), new Color(.3f,.85f,1), new Color(.28f,.22f,.65f), new Color(1,.35f,.1f) };
        public bool SkillHeld;
        public bool Paused => panel != 0;
        public float[] Health = { 100,100,100,100 };
        public float[] Energy = { 0,0,0,0 };
        public int Active { get; private set; }
        public int Shards { get; private set; }
        public int Kills { get; private set; }
        public int BeaconMask { get; private set; }
        public bool Victory { get; private set; }
        public bool BossUnlocked => CombatRules.BossUnlocked(BeaconMask, Kills);
        public float Cooldown => Mathf.Max(0, skills[Active] - Time.time);
        public float InvulnerableUntil { get; private set; }
        public int panel;
        public string Notice { get; private set; } = "Найдите и активируйте три резонатора";
        public string Area => player.transform.position.z > 65 ? "Руины" : player.transform.position.x < -25 ? "Порт Каридана" : player.transform.position.x > 25 ? "Лес" : "Каридан";
        readonly float[] skills = new float[4];
        float attackUntil, dodgeUntil, parryUntil, parryCooldown, messageUntil;
        int combo;
        Vector3 dashDirection;
        float dashUntil;
        CharacterController body;
        GameHud hud;
        Vector3 start;

        [Serializable] sealed class SaveData
        {
            public int version = 1, shards, kills, mask;
            public bool victory;
        }

        void Start()
        {
            body = player.GetComponent<CharacterController>();
            start = player.transform.position;
            hud = gameObject.AddComponent<GameHud>();
            hud.game = this;
            Load();
            Switch(0);
        }

        void Update()
        {
            player.enabled = !Paused;
            if (Paused) return;
            if (dashUntil > Time.time) body.Move(dashDirection * (Time.deltaTime * 18));
            if (Active == 2 && SkillHeld && Energy[2] > 0)
            {
                Energy[2] = Mathf.Max(0, Energy[2] - Time.deltaTime * 14);
                InvulnerableUntil = Time.time + .06f;
                body.Move(player.transform.forward * (Time.deltaTime * 3));
            }
            for (int i = 0; i < beacons.Length; i++)
                beacons[i].Rotate(Vector3.up, Time.deltaTime * 24, Space.World);
            if (Time.time > messageUntil && messageUntil > 0) Notice = Victory ? "Каридан защищён. Можно продолжить исследование" : "Резонаторы " + BitCount(BeaconMask) + "/3 · Тихие " + Mathf.Min(Kills,6) + "/6";
        }

        static int BitCount(int mask) => (mask & 1) + ((mask >> 1) & 1) + ((mask >> 2) & 1);
        public void Message(string text) { Notice = text; messageUntil = Time.time + 4; }

        public void Switch(int index)
        {
            if (index < 0 || index > 3 || Health[index] <= 0) return;
            Active = index;
            SkillHeld = false;
            for (int i = 0; i < weapons.Length; i++) weapons[i].gameObject.SetActive(i == index);
        }

        public void Attack()
        {
            if (Paused || Time.time < attackUntil) return;
            if (Time.time > attackUntil + .9f) combo = 0;
            combo = (combo + 1) % 3;
            attackUntil = Time.time + .34f;
            Strike(Active == 2 ? 19 + combo * 7 : 18 + combo * 5, 3.5f, false);
            weapons[Active].localRotation = Quaternion.Euler(0, combo * 40, -35 - combo * 20);
        }

        public void Skill()
        {
            if (Paused || Cooldown > 0) return;
            skills[Active] = Time.time + (Active == 1 ? 5 : 6);
            if (Active == 1) Dash(0.35f);
            Strike(Active == 0 ? 55 : 44, Active == 3 ? 7 : 5, Active == 2);
        }

        public void Ultimate()
        {
            if (Paused || Energy[Active] < 100) { Message("Для ульты нужно 100 энергии"); return; }
            Energy[Active] = 0;
            InvulnerableUntil = Time.time + .8f;
            Strike(Active == 2 ? 150 : 120, Active == 1 ? 15 : 10, true);
            if (Active == 0) for (int i = 0; i < 4; i++) Health[i] = Mathf.Min(100, Health[i] + 45);
            if (Active == 3) Dash(.25f);
            Message(Names[Active] + " · ульта");
        }

        void Strike(float damage, float radius, bool radial)
        {
            Vector3 position = player.transform.position;
            Pulse(position, radius, Colors[Active]);
            int hits = 0;
            foreach (var enemy in enemies)
            {
                if (!enemy || !enemy.gameObject.activeInHierarchy || enemy.Dead) continue;
                Vector3 delta = enemy.transform.position - position;
                if (delta.magnitude > radius || (!radial && Vector3.Dot(player.transform.forward, delta.normalized) < .15f)) continue;
                if (Physics.Linecast(position + Vector3.up, enemy.transform.position + Vector3.up, out RaycastHit hit,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.transform != enemy.transform) continue;
                enemy.Hit(damage, Active);
                hits++;
            }
            if (hits > 0)
            {
                Energy[Active] = Mathf.Min(100, Energy[Active] + 9 * hits);
                if (Active == 0) Health[0] = Mathf.Min(100, Health[0] + 3 * hits);
            }
            player.sound.GetComponent<AudioSource>().PlayOneShot(player.sound.leap, .45f);
        }

        public void Dodge()
        {
            if (Paused || Time.time < dodgeUntil) return;
            dodgeUntil = Time.time + .9f;
            InvulnerableUntil = Time.time + .38f;
            Dash(.26f);
        }
        void Dash(float duration)
        {
            dashDirection = player.transform.forward;
            dashUntil = Time.time + duration;
            Pulse(player.transform.position, 1, Colors[Active]);
        }
        public void Parry()
        {
            if (Paused || Time.time < parryCooldown) return;
            parryCooldown = Time.time + .9f;
            parryUntil = Time.time + .28f;
            Pulse(player.transform.position, 1.8f, Color.white);
        }
        public void TakeDamage(float amount, SilentEnemy attacker)
        {
            if (Paused) return;
            if (Time.time < parryUntil)
            {
                attacker.Hit(65, Active);
                Energy[Active] = Mathf.Min(100, Energy[Active] + 25);
                Message("Парирование");
                return;
            }
            if (Time.time < InvulnerableUntil) return;
            Health[Active] = Mathf.Max(0, Health[Active] - amount);
            InvulnerableUntil = Time.time + .4f;
            if (Health[Active] > 0) return;
            for (int i = 0; i < 4; i++) if (Health[i] > 0) { Switch(i); return; }
            for (int i = 0; i < 4; i++) Health[i] = 100;
            Teleport(start);
            Message("Команда вернулась в Каридан");
        }
        public void Defeated(SilentEnemy enemy)
        {
            Shards += enemy.boss ? 50 : 5;
            Kills++;
            if (enemy.boss) Victory = true;
            Save();
            Message(enemy.boss ? "Победа · получено 50 осколков" : "+5 осколков");
        }
        public void Interact()
        {
            for (int i = 0; i < beacons.Length; i++)
            {
                if (Vector3.Distance(player.transform.position, beacons[i].position) > 5) continue;
                BeaconMask |= 1 << i;
                for (int j = 0; j < 4; j++) Health[j] = 100;
                Save();
                Message("Резонатор активирован. Команда восстановлена");
                return;
            }
            Message("Подойдите к светящемуся резонатору");
        }
        public void Travel(int index)
        {
            if ((BeaconMask & (1 << index)) == 0) { Message("Сначала активируйте этот резонатор"); return; }
            Teleport(beacons[index].position + Vector3.back * 3);
            Open(0);
        }
        void Teleport(Vector3 point)
        {
            body.enabled = false;
            player.transform.position = new Vector3(point.x,.15f,point.z);
            body.enabled = true;
            player.orbit.Recenter();
        }
        public void Heal()
        {
            if (Shards < 10) { Message("Нужно 10 осколков"); return; }
            Shards -= 10;
            for (int i = 0; i < 4; i++) Health[i] = Mathf.Min(100, Health[i] + 40);
            Save();
        }
        public void Open(int page)
        {
            panel = page;
            SkillHeld = false;
            Time.timeScale = page == 0 ? 1 : 0;
        }
        public void Pulse(Vector3 point, float radius, Color color)
        {
            var effect = Instantiate(effectPrefab, point + Vector3.up * .15f, Quaternion.identity);
            var properties = new MaterialPropertyBlock();
            properties.SetColor("_BaseColor", color);
            effect.GetComponent<Renderer>().SetPropertyBlock(properties);
            effect.GetComponent<EchoEffect>().radius = radius;
        }
        void Save()
        {
            var data = new SaveData { shards = Shards, kills = Kills, mask = BeaconMask, victory = Victory };
            PlayerPrefs.SetString("Sonoria.Campaign.v1", JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
        void Load()
        {
            try
            {
                var data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString("Sonoria.Campaign.v1", "{}"));
                if (data == null || data.version != 1) return;
                Shards = Mathf.Clamp(data.shards,0,1000000);
                Kills = Mathf.Clamp(data.kills,0,1000000);
                BeaconMask = data.mask & 7;
                Victory = data.victory;
            }
            catch (ArgumentException) { Message("Сохранение повреждено. Начата новая сессия"); }
        }
        void OnApplicationPause(bool paused) { if (paused) { SkillHeld = false; Save(); } }
        void OnApplicationFocus(bool focused) { if (!focused) SkillHeld = false; }
        void OnDestroy() { Time.timeScale = 1; }
    }
}
