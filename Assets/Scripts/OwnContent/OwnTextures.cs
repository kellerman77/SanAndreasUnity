using UnityEngine;

namespace VasyaCity
{
    /// <summary> Placeholder textures for UI, drawn from code. </summary>
    public static class OwnTextures
    {
        private const int IconSize = 64;

        public static Texture2D CreateDisc(Color color)
        {
            return CreateIcon(color, p => p.magnitude < 0.8f);
        }

        /// <summary> Triangle which points in the given direction. </summary>
        public static Texture2D CreateArrow(Vector2 direction, Color color)
        {
            Vector2 side = new Vector2(-direction.y, direction.x);
            return CreateIcon(color, p =>
            {
                float along = Vector2.Dot(p, direction);
                return along > -0.7f && Mathf.Abs(Vector2.Dot(p, side)) < (0.9f - along) * 0.4f;
            });
        }

        private static Texture2D CreateIcon(Color color, System.Predicate<Vector2> isInside)
        {
            var texture = new Texture2D(IconSize, IconSize, TextureFormat.ARGB32, false);
            for (int y = 0; y < IconSize; y++)
            {
                for (int x = 0; x < IconSize; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f) / IconSize * 2f - Vector2.one;
                    texture.SetPixel(x, y, isInside(p) ? color : Color.clear);
                }
            }
            texture.Apply();
            return texture;
        }

        /// <summary> Draws the whole world, with the city in the center. </summary>
        public static Texture2D CreateMap(int textureSize, float worldSize)
        {
            var texture = new Texture2D(textureSize, textureSize, TextureFormat.ARGB32, false);

            var pixels = new Color32[textureSize * textureSize];
            float metersPerPixel = worldSize / textureSize;

            for (int y = 0; y < textureSize; y++)
            {
                for (int x = 0; x < textureSize; x++)
                {
                    pixels[y * textureSize + x] = OwnCity.GetMapColor(
                        (x + 0.5f) * metersPerPixel - worldSize * 0.5f,
                        (y + 0.5f) * metersPerPixel - worldSize * 0.5f);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }
    }
}
