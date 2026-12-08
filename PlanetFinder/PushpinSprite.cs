using UnityEngine;

namespace PlanetFinderMod
{
    /// <summary>
    /// Rasterizes the thumbtack once into a white sprite, so the icon is tinted by the normal
    /// UIButton transitions. No font glyph and no texture from another mod.
    /// </summary>
    internal static class PushpinSprite
    {
        private const int Size = 36;
        private const int SuperSample = 4;
        private static Sprite cached;

        internal static Sprite Get()
        {
            if (cached != null)
            {
                return cached;
            }
            int m = Size;
            Color32 clear = new Color32(255, 255, 255, 0);
            Texture2D tex = new Texture2D(m, m, TextureFormat.RGBA32, false);
            tex.name = "pushpin";
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color32[] pixels = new Color32[m * m];
            for (int y = 0; y < m; y++)
            {
                for (int x = 0; x < m; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < SuperSample; sy++)
                    {
                        for (int sx = 0; sx < SuperSample; sx++)
                        {
                            //sample the same normalized geometry the vector version used
                            float u = (x + (sx + 0.5f) / SuperSample) / m - 0.5f;
                            float v = (y + (sy + 0.5f) / SuperSample) / m - 0.5f;
                            if (Inside(u, v))
                            {
                                hits++;
                            }
                        }
                    }
                    byte alpha = (byte)(255 * hits / (SuperSample * SuperSample));
                    pixels[y * m + x] = hits == 0 ? clear : new Color32(255, 255, 255, alpha);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            cached = Sprite.Create(tex, new Rect(0f, 0f, m, m), new Vector2(0.5f, 0.5f), 100f);
            cached.name = "pushpin";
            return cached;
        }

        private static bool Inside(float x, float y)
        {
            if (x >= -0.30f && x <= 0.30f && y >= 0.23f && y <= 0.36f) return true;
            if (x >= -0.15f && x <= 0.15f && y >= -0.01f && y <= 0.25f) return true;
            if (x >= -0.25f && x <= 0.25f && y >= -0.13f && y <= 0.01f) return true;
            return InTriangle(x, y, -0.055f, -0.12f, 0f, -0.42f, 0.055f, -0.12f);
        }

        private static bool InTriangle(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
        {
            float d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
            float d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
            float d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
            bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(hasNegative && hasPositive);
        }
    }
}
