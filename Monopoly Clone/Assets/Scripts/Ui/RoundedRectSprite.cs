using UnityEngine;

namespace Ui
{
    /// <summary>
    /// Builds a rounded-corner sprite at runtime so the refreshed buttons
    /// and panels do not need any imported texture assets.
    /// </summary>
    public static class RoundedRectSprite
    {
        private const int Size = 64;
        private static Sprite _cached;

        public static Sprite Get()
        {
            if (_cached != null)
            {
                return _cached;
            }

            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var radius = Size * 0.25f;

            for (var y = 0; y < Size; y++)
            {
                for (var x = 0; x < Size; x++)
                {
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, CornerAlpha(x, y, radius)));
                }
            }

            texture.Apply();

            // A generous border keeps the corners circular when the sprite
            // is stretched across buttons of very different widths.
            var border = new Vector4(radius, radius, radius, radius);
            _cached = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, border);

            return _cached;
        }

        /// <summary>
        /// Antialiased coverage for a pixel, based on its distance from the
        /// nearest corner centre.
        /// </summary>
        private static float CornerAlpha(int x, int y, float radius)
        {
            var px = x + 0.5f;
            var py = y + 0.5f;

            var cx = Mathf.Clamp(px, radius, Size - radius);
            var cy = Mathf.Clamp(py, radius, Size - radius);

            var distance = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));

            return Mathf.Clamp01(radius - distance + 0.5f);
        }
    }
}
