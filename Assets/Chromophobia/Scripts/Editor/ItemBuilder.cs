using Chromophobia.Items;
using UnityEditor;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>Monta os itens com sprites placeholder e um brilho para achá-los no escuro.</summary>
    public static class ItemBuilder
    {
        private static T Make<T>(Transform parent, string name, Vector2 pos, Vector2 size, Color color, bool circle) where T : Pickup
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.AddComponent<CircleCollider2D>().radius = 0.45f;
            GameObject visual = Kit.Block(go.transform, "Visual", pos, size, color, 8, circle ? PlaceholderSprites.Circle : null);
            Kit.Glow(go.transform, color, 1.4f, 0.7f);
            var p = go.AddComponent<T>();
            EditorUtils.Set(p, "visual", visual.transform);
            return p;
        }

        public static CandlePickup Candle(Transform parent, Vector2 pos) =>
            Make<CandlePickup>(parent, "Candle", pos, new Vector2(0.18f, 0.42f), new Color(1f, 0.92f, 0.75f), false);

        public static EnergyPickup Flask(Transform parent, Vector2 pos)
        {
            var p = Make<EnergyPickup>(parent, "PigmentFlask", pos, new Vector2(0.4f, 0.4f), new Color(0.9f, 0.45f, 0.8f), true);
            p.Configure("Frasco de pigmento", 35f);
            EditorUtility.SetDirty(p);
            return p;
        }

        public static EnergyPickup Oil(Transform parent, Vector2 pos)
        {
            var p = Make<EnergyPickup>(parent, "OilCan", pos, new Vector2(0.3f, 0.45f), new Color(0.85f, 0.75f, 0.35f), false);
            p.Configure("Óleo para a lanterna", 35f);
            EditorUtility.SetDirty(p);
            return p;
        }

        public static MemoryFragment Fragment(Transform parent, string id, string title, string text, Vector2 pos)
        {
            var f = Make<MemoryFragment>(parent, "Fragment_" + id, pos, new Vector2(0.4f, 0.4f), new Color(0.75f, 0.95f, 1f), false);
            f.transform.Find("Visual").localRotation = Quaternion.Euler(0f, 0f, 45f);
            f.Configure(id, title, text);
            EditorUtility.SetDirty(f);
            return f;
        }
    }
}
