using System.Collections.Generic;
using Chromophobia.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Chromophobia.EditorTools
{
    /// <summary>Peças das fases: tiles/Tilemap do chão, prédios, carros, dicas, saída e limites.</summary>
    public static class LevelKit
    {
        public const string TilesFolder = EditorUtils.Root + "/Art/Tiles";
        private static readonly Dictionary<string, Tile> Cache = new Dictionary<string, Tile>();

        /// <summary>Tile placeholder de cor sólida (troque o sprite depois).</summary>
        public static Tile Tile(string name, Color color)
        {
            string path = $"{TilesFolder}/Tile_{name}.asset";
            if (Cache.TryGetValue(path, out Tile t) && t != null) return t;
            t = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (t == null)
            {
                EditorUtils.EnsureFolder(TilesFolder);
                t = ScriptableObject.CreateInstance<Tile>();
                t.sprite = PlaceholderSprites.Square;
                t.color = color;
                t.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;
                AssetDatabase.CreateAsset(t, path);
            }
            Cache[path] = t;
            return t;
        }

        public static Tilemap Ground(string name, int order)
        {
            Grid grid = Object.FindFirstObjectByType<Grid>();
            if (grid == null) grid = new GameObject("Grid").AddComponent<Grid>();
            var go = new GameObject(name);
            go.transform.SetParent(grid.transform, false);
            var map = go.AddComponent<Tilemap>();
            var r = go.AddComponent<TilemapRenderer>();
            r.sortingOrder = order;
            r.sharedMaterial = Kit.WorldMaterial;
            return map;
        }

        /// <summary>Preenche as células [x0, x1) × [y0, y1).</summary>
        public static void Fill(Tilemap map, int x0, int y0, int x1, int y1, TileBase tile)
        {
            for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++)
                map.SetTile(new Vector3Int(x, y, 0), tile);
        }

        public static GameObject Building(Transform parent, string name, float x0, float x1, float y0, float y1, Color color)
        {
            Rect r = Rect.MinMaxRect(x0, y0, x1, y1);
            GameObject b = Kit.Wall(parent, name, r.center, r.size, color, Kit.WorldMaterial);
            int n = Mathf.Max(1, Mathf.FloorToInt(r.width / 2.5f));
            for (int i = 0; i < n; i++)
            {
                GameObject w = Kit.Block(parent, $"{name}_Window{i}", new Vector2(r.xMin + (i + 0.5f) * r.width / n, r.center.y),
                    new Vector2(0.9f, 0.9f), new Color(0.95f, 0.85f, 0.5f), 1, null, Kit.WorldMaterial);
                w.transform.SetParent(b.transform, true);
            }
            return b;
        }

        public static GameObject Car(Transform parent, string name, Vector2 pos, Color color)
        {
            GameObject car = Kit.Prop(parent, name, pos, new Vector2(3f, 1.5f), color, solid: true, order: 3);
            Kit.Block(car.transform, "Windshield", pos + new Vector2(0.6f, 0f), new Vector2(0.4f, 1.1f), new Color(0.6f, 0.8f, 0.95f), 4, null, Kit.WorldMaterial)
                .transform.SetParent(car.transform, true);
            return car;
        }

        public static void Flowers(Transform parent, string name, Rect area, int count, int seed)
        {
            var rng = new System.Random(seed);
            Color[] palette = { new(0.95f, 0.3f, 0.35f), new(1f, 0.8f, 0.25f), new(0.95f, 0.55f, 0.8f), new(0.6f, 0.4f, 0.95f), Color.white };
            for (int i = 0; i < count; i++)
            {
                var p = new Vector2(area.xMin + (float)rng.NextDouble() * area.width, area.yMin + (float)rng.NextDouble() * area.height);
                Kit.Prop(parent, $"{name}_{i}", p, Vector2.one * (0.3f + (float)rng.NextDouble() * 0.25f), palette[rng.Next(palette.Length)], circle: true);
            }
        }

        public static HintTrigger Hint(Transform parent, string name, Rect area, string text)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = area.center;
            go.AddComponent<BoxCollider2D>().size = area.size;
            var h = go.AddComponent<HintTrigger>();
            h.Configure(text);
            EditorUtility.SetDirty(h);
            return h;
        }

        public static LevelExit Exit(Transform parent, Vector2 pos, Vector2 size, string next)
        {
            var go = new GameObject("LevelExit");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.AddComponent<BoxCollider2D>().size = size;
            var e = go.AddComponent<LevelExit>();
            e.Configure(next);
            Kit.Glow(go.transform, new Color(0.9f, 0.95f, 1f), Mathf.Max(size.x, size.y) * 0.5f, 0.5f);
            return e;
        }

        /// <summary>Paredes invisíveis nas bordas da fase.</summary>
        public static void Bounds(Transform parent, Rect r)
        {
            void W(string n, Vector2 c, Vector2 s)
            {
                var go = new GameObject(n);
                go.transform.SetParent(parent, false);
                go.transform.position = c;
                go.layer = LayerMask.NameToLayer(ProjectCheck.LayerWall);
                go.AddComponent<BoxCollider2D>().size = s;
            }
            W("Bound_N", new Vector2(r.center.x, r.yMax + 0.5f), new Vector2(r.width + 2f, 1f));
            W("Bound_S", new Vector2(r.center.x, r.yMin - 0.5f), new Vector2(r.width + 2f, 1f));
            W("Bound_W", new Vector2(r.xMin - 0.5f, r.center.y), new Vector2(1f, r.height + 2f));
            W("Bound_E", new Vector2(r.xMax + 0.5f, r.center.y), new Vector2(1f, r.height + 2f));
        }
    }
}
