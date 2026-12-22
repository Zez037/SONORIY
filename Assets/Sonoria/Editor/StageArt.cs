using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sonoria.Editor
{
    internal sealed partial class StageArt
    {
        static string Art => StageBuilder.Root + "/Art/";
        readonly Material slate, blue, snow, brass, mint, plum, coral, tile, tileB, jade;
        readonly Mesh box, drum, gem, spire, shell, taper, flare;
        int index;

        internal StageArt()
        {
            slate = Paint("Basalt", "#26324D");
            blue = Paint("Ultramarine", "#354476");
            snow = Paint("Porcelain", "#FFF3DC");
            brass = Paint("Ochre", "#F4B458");
            mint = Paint("Resonance", "#74FFE4", true);
            plum = Paint("Ink", "#27203E");
            coral = Paint("Vermilion", "#F04E54");
            tile = Paint("Limestone", "#D1CDD2");
            tileB = Paint("Pearl", "#DFDADA");
            jade = Paint("Celadon", "#258C97");
            box = Solid("Cube", 4, .707107f, .707107f, .707107f, 45);
            drum = Solid("Drum", 32, .5f, .5f, .5f);
            gem = Solid("Prism", 6, .015f, .5f, .015f);
            spire = Solid("Needle", 6, .5f, .34f, .019f);
            shell = Solid("Shell", 12, .32f, .5f, .39f);
            taper = Solid("Taper", 10, .36f, .43f, .5f);
            flare = Solid("Flare", 10, .5f, .425f, .35f);
        }

        static Material Paint(string name, string hex, bool luminous = false)
        {
            string path = Art + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find(luminous ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            if (!shader || !ColorUtility.TryParseHtmlString(hex, out Color tint))
                throw new InvalidOperationException(name);
            if (!material)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.SetColor("_BaseColor", tint);
            if (!luminous) material.SetFloat("_Smoothness", .22f);
            EditorUtility.SetDirty(material);
            return material;
        }

        // Flat-shaded rings. Duplicate vertices across edges to retain the facets.
        static Mesh Solid(string name, int sides, float bottom, float middle, float top, float degrees = 0)
        {
            string path = Art + name + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh) { mesh = new Mesh { name = name }; AssetDatabase.CreateAsset(mesh, path); }
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var uvs = new List<Vector2>();
            Vector3 Ring(int i, float y, float radius)
            {
                float theta = 2 * Mathf.PI * (i % sides) / sides + degrees * Mathf.Deg2Rad;
                return new Vector3(radius * Mathf.Cos(theta), y, radius * Mathf.Sin(theta));
            }
            void Triangle(Vector3 a, Vector3 b, Vector3 c)
            {
                int p = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                triangles.Add(p); triangles.Add(p + 1); triangles.Add(p + 2);
                uvs.Add(Vector2.zero); uvs.Add(Vector2.up); uvs.Add(Vector2.right);
            }
            void Band(int i, float y, float r, float next)
            {
                Vector3 a = Ring(i, y, r), b = Ring(i, y + .5f, next);
                Vector3 c = Ring(i + 1, y + .5f, next), d = Ring(i + 1, y, r);
                Triangle(a, b, c);
                Triangle(a, c, d);
            }
            for (int i = 0; i < sides; i++)
            {
                Band(i, -.5f, bottom, middle);
                Band(i, 0, middle, top);
                Triangle(Vector3.down * .5f, Ring(i, -.5f, bottom), Ring(i + 1, -.5f, bottom));
                Triangle(Vector3.up * .5f, Ring(i + 1, .5f, top), Ring(i, .5f, top));
            }
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        internal static Transform Node(Transform parent, string name, Vector3 position)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        Transform Part(Transform parent, Mesh mesh, Material paint, float x, float y, float z,
            float w, float h, float d, bool solid = false, float roll = 0, float pitch = 0, float yaw = 0)
        {
            var t = Node(parent, paint.name + " " + ++index, new Vector3(x, y, z));
            t.localScale = new Vector3(w, h, d);
            t.localRotation = Quaternion.Euler(pitch, yaw, roll);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = t.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = paint;
            if (paint == mint || h < .04f) renderer.shadowCastingMode = ShadowCastingMode.Off;
            if (solid) t.gameObject.AddComponent<BoxCollider>().size = Vector3.one;
            return t;
        }
    }
}
