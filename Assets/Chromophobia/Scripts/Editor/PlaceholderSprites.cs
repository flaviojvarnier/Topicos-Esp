using System.IO;
using UnityEditor;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>Gera sprites brancos (quadrado/círculo) a 32 PPU; a cor vem do SpriteRenderer.</summary>
    public static class PlaceholderSprites
    {
        public static Sprite Square => GetOrCreate("Square", false);
        public static Sprite Circle => GetOrCreate("Circle", true);

        private static Sprite GetOrCreate(string name, bool circle)
        {
            string path = $"{EditorUtils.Placeholders}/{name}.png";
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;

            EditorUtils.EnsureFolder(EditorUtils.Placeholders);
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                byte a = 255;
                if (circle)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f));
                    a = (byte)(Mathf.Clamp01(n / 2f - d) * 255f);
                }
                px[y * n + x] = new Color32(255, 255, 255, a);
            }
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);

            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 32;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
