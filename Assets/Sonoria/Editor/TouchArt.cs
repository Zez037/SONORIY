using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Sonoria.Editor
{
    internal static class TouchArt
    {
        enum Glyph { Compass, Thumb, Jump }
        static readonly Color Ivory = new Color(1,.97f,.87f,.96f);
        static readonly Color Aqua = new Color(.55f,1,.93f,.98f);
        static readonly Color Gold = new Color(1,.79f,.48f,.96f);

        internal static StageInput Create(Transform parent)
        {
            var screen = new GameObject("Touch", typeof(RectTransform), typeof(Canvas));
            screen.transform.SetParent(parent, false);
            screen.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var input = screen.AddComponent<StageInput>();
            input.pad = Image(screen.transform, Glyph.Compass, 201);
            input.knob = Image(screen.transform, Glyph.Thumb, 88);
            input.jump = Image(screen.transform, Glyph.Jump, 144);
            return input;
        }

        static RawImage Image(Transform parent, Glyph glyph, float size)
        {
            var element = new GameObject(glyph.ToString(), typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            element.transform.SetParent(parent, false);
            var image = element.GetComponent<RawImage>();
            image.raycastTarget = false;
            image.texture = Bake(glyph);
            var rect = image.rectTransform;
            rect.sizeDelta = Vector2.one * size;
            bool right = glyph == Glyph.Jump;
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.anchoredPosition = right ? new Vector2(1137,148) : new Vector2(173,154);
            return image;
        }

        static Texture2D Bake(Glyph glyph)
        {
            const int n = 256;
            string path = StageBuilder.Root + "/UI/" + glyph + ".asset";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (!texture)
            {
                texture = new Texture2D(n,n,TextureFormat.RGBA32,false);
                AssetDatabase.CreateAsset(texture, path);
            }
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            var colors = new Color32[n*n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Color sum = Color.clear;
                for (int a = 0; a < 2; a++)
                for (int b = 0; b < 2; b++)
                {
                    Color c = Sample(glyph, (2*x + .5f + a)/n - 1, (2*y + .5f + b)/n - 1);
                    sum += new Color(c.r*c.a,c.g*c.a,c.b*c.a,c.a);
                }
                colors[y*n + x] = sum.a > 0 ? new Color(sum.r / sum.a, sum.g / sum.a, sum.b / sum.a, sum.a*.25f)
                                            : new Color(1,1,1,0);
            }
            texture.SetPixels32(colors);
            texture.Apply(false,false);
            EditorUtility.SetDirty(texture);
            return texture;
        }

        static Color Sample(Glyph glyph, float x, float y)
        {
            float r = Mathf.Sqrt(x*x+y*y);
            float a = Mathf.Abs(x), b = Mathf.Abs(y);
            if (r > .99f) return Color.clear;
            Color c = new Color(.055f,.105f,.21f,.53f + .21f*r);
            if (glyph == Glyph.Compass)
            {
                float tip = Mathf.Min(a,b) * 1.5f + Mathf.Abs(Mathf.Max(a,b) - .861f);
                if (tip < .108f) return tip < .055f ? Aqua : Ivory;
                if (r > .93f) return Color.clear;
                if (r > .913f || Mathf.Abs(r-.786f)<.011f) return Ivory;
                if (Mathf.Abs(r-.66f)<.006f) return Aqua;
                return new Color(.045f,.098f,.19f,.39f + .19f*r);
            }
            if (glyph == Glyph.Thumb)
            {
                if (r > .958f) return Color.clear;
                if (r > .905f || a+b < .21f) return Ivory;
                if (r > .805f) return c;
                return Color.Lerp(Aqua,new Color(.09f,.4f,.52f,.97f),r);
            }

            if (r > .961f) return Color.clear;
            if (r > .928f) return Gold;
            if (Mathf.Abs(r-.81f) < .014f) return Aqua;
            if (Mathf.Abs(y - .45f + .86f*a) < .085f && a < .45f) return Ivory;
            if (a < .066f && y < .4f && y > -.19f) return Ivory;
            if (a + .76f*Mathf.Abs(y + .41f) < .118f) return Gold;
            if (a > .16f && a < .47f && Mathf.Abs(y + .47f - a*.30f)<.029f) return Aqua;
            return c;
        }
    }
}
