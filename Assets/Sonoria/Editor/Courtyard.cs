using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sonoria.Editor
{
    internal sealed partial class StageArt
    {
        internal GameObject Court()
        {
            var root = new GameObject("ВРЕМЕННО • Испытательная площадка").transform;
            var sun = Node(root, "Sun", Vector3.up * 10).gameObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(44, -37, 0);
            sun.color = new Color(1f,.91f,.77f);
            sun.intensity = 1.23f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .72f;
            sun.shadowBias = .045f;
            sun.shadowNormalBias = .32f;

            Part(root, box, slate, 0,-.99f,0, 36,1.66f,36);
            Part(root, box, brass, 0,-.32f,0, 36.08f,.093f,36.08f);
            var ground = root.gameObject.AddComponent<BoxCollider>();
            ground.center = Vector3.down * .9f;
            ground.size = new Vector3(36,1.8f,36);
            for (int x = -4; x < 4; x++)
            for (int z = -4; z < 4; z++)
                Part(root, box, (x + z) % 2 == 0 ? tile : tileB,
                    4.5f*x + 2.25f,-.09f,4.5f*z + 2.25f, 4.478f,.18f,4.478f);

            Part(root, drum, slate, 0,.003f,0, 10,.008f,10);
            Part(root, drum, brass, 0,.009f,0, 9.67f,.006f,9.67f);
            Part(root, drum, jade, 0,.015f,0, 9.49f,.006f,9.49f);
            Part(root, drum, blue, 0,.021f,0, 8.3f,.006f,8.3f);
            for (int i = 0; i < 16; i++)
            {
                var ray = Node(root, "Inlay " + i, Vector3.zero);
                ray.localRotation = Quaternion.Euler(0, 22.5f*i, 0);
                Part(ray, box, i%4 == 0 ? mint : snow, 0,.024f,4.425f, .244f,.006f,.244f, yaw:45);
                if (i%2 == 0)
                    Part(ray, gem, i%4 == 0 ? brass : tile, 0,.028f,2.1f, .718f,i%4 == 0 ? 3.6f : 2.47f,.007f, pitch:90);
            }
            Part(root, drum, brass, 0,.036f,0, 1.56f,.007f,1.56f);
            Part(root, drum, mint, 0,.043f,0, 1.32f,.007f,1.32f);

            // A low staircase leads to the west platform, a continuous slope to the east one.
            for (int i = 0; i < 8; i++)
            {
                float h = .225f * (i + 1);
                Part(root, box, i%2 == 0 ? snow : tile, -10,h*.5f,-2 + i*.56f, 4,h,.56f,true);
            }
            Part(root, box, tileB, -10,.9f,4.7f, 4,1.8f,5,true);
            float angle = Mathf.Atan2(1.8f, 5) * Mathf.Rad2Deg;
            Part(root, box, tileB, 10,.8059f,.2339f, 4,.2f,Mathf.Sqrt(25 + 1.8f*1.8f),true,pitch:-angle);
            Part(root, box, tileB, 10,.9f,5.2f, 4,1.8f,5,true);
            for (int i = 0; i < 3; i++)
            {
                float h = .52f + i * .41f;
                Part(root, box, blue, -5 + i*4.97f,h*.5f,-12, 2.4f,h,2.4f,true);
                Part(root, box, brass, -5 + i*4.97f,h-.11f,-12, 2.42f,.08f,2.42f);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                Pillar(root, s*3.85f, 10, 6.2f);
                Pillar(root, s*6.4f, -.7f, 3.6f);
                Pillar(root, s*14.9f, -9, 5.1f);
                Pillar(root, s*14.9f, 13, 7.5f);
                Part(root, box, brass, s*5.04f,5.62f,10, 3,.074f,.15f);
                Part(root, box, jade, s*5.64f,3.89f,10, 1.37f,3.45f,.042f);
                Part(root, box, brass, s*5.64f,2.39f,9.96f, 1.37f,.081f,.042f);
                Part(root, gem, snow, s*5.64f,3.98f,9.96f, .84f,1.66f,.042f);
                Part(root, gem, jade, s*5.64f,3.98f,9.92f, .42f,1.05f,.043f);
            }
            Part(root, box, slate, 0,6.32f,10, 9.61f,.49f,1.06f,true);
            Part(root, box, brass, 0,6.63f,10, 9.82f,.132f,1.21f);
            Part(root, gem, brass, 0,6.22f,9.38f, 1.58f,2.56f,.27f);
            Part(root, gem, mint, 0,6.22f,9.17f, .85f,1.81f,.27f);
            for (int i = 0; i < 21; i++)
            {
                float a = 2 * Mathf.PI * i / 21;
                float r = 48 + 11 * Mathf.Sin(i * 11);
                float h = 13 + 10 * Mathf.Cos(i * 7);
                Part(root, spire, i%3 == 0 ? jade : blue, r*Mathf.Sin(a), -11, r*Mathf.Cos(a),
                    9, h + 15, 9, roll:5*Mathf.Cos(i));
            }
            return root.gameObject;
        }

        void Pillar(Transform root, float x, float z, float height)
        {
            var p = Node(root, "Pylon " + ++index, new Vector3(x, 0, z));
            Part(p, box, slate, 0,.27f,0, 1.68f,.54f,1.68f,true);
            Part(p, box, brass, 0,.55f,0, 1.55f,.106f,1.55f);
            Part(p, box, snow, 0,height*.5f,0, 1.15f,height,1.15f,true);
            Part(p, box, blue, 0,height*.5f,0, .46f,height-.14f,1.161f);
            Part(p, box, brass, 0,height-.52f,0, 1.23f,.17f,1.23f);
            Part(p, box, slate, 0,height-.15f,0, 1.52f,.34f,1.52f,true);
            Part(p, gem, mint, 0,height*.56f,-.6f, .284f,1.36f,.093f);
            Part(p, spire, brass, 0,height+.65f,0, .93f,1.36f,.93f);
        }

        internal void LightScene(Light sun)
        {
            string path = Art + "HighSky.mat";
            var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Sonoria/HighSky");
            if (!shader || ShaderUtil.ShaderHasError(shader))
                throw new InvalidOperationException("Ошибка шейдера HighSky.");
            if (!sky) { sky = new Material(shader); AssetDatabase.CreateAsset(sky, path); }
            RenderSettings.skybox = sky;
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.64f,.78f,.96f);
            RenderSettings.ambientEquatorColor = new Color(.55f,.58f,.79f);
            RenderSettings.ambientGroundColor = new Color(.45f,.38f,.56f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.72f,.86f,.97f);
            RenderSettings.fogStartDistance = 13;
            RenderSettings.fogEndDistance = 69;
        }
    }
}
