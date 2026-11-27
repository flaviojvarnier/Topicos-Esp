using Chromophobia.Core;
using Chromophobia.Items;
using Chromophobia.Paint;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Etapa 2/Criar Cena de Teste — tinta: sala cinza, Lanterna Amarela,
    /// mural e jardim (zonas amarelas) e uma ponte escondida sobre um buraco.
    /// </summary>
    public static class Stage2Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/Test_Etapa2.unity";

        [MenuItem("Tools/Chromophobia/Etapa 2/Criar Cena de Teste")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(-8f, -4f), 0.2f, new Color(0.65f, 0.7f, 0.85f));
            Kit.ColorMask(new Rect(-16f, -11f, 32f, 22f));
            Transform room = Kit.TestRoom(Kit.WorldMaterial, new Color(0.62f, 0.5f, 0.38f));

            LanternPickup(room, PaintColor.Yellow, new Vector2(-6f, -4f),
                "Lanterna Amarela! Aponte para o cinza e veja a cor voltar. (2 / roda do mouse troca a cor)");

            Color[] palette = { new(0.95f, 0.3f, 0.3f), new(1f, 0.75f, 0.2f), new(0.3f, 0.7f, 0.35f), new(0.3f, 0.5f, 0.95f), new(0.7f, 0.35f, 0.85f) };

            // Mural (perto do início).
            var mural = new GameObject("Mural").transform;
            mural.SetParent(room, false);
            for (int i = 0; i < 8; i++)
                Kit.Prop(mural, $"Stripe_{i}", new Vector2(-13.5f + i, 9.6f), new Vector2(0.95f, 0.8f), palette[i % palette.Length], order: 3);
            for (int i = 0; i < 6; i++)
                Kit.Prop(mural, $"Flower_{i}", new Vector2(-13f + i * 1.3f, 8.2f + (i % 2) * 0.4f), new Vector2(0.5f, 0.5f), palette[(i + 2) % palette.Length], circle: true);
            Kit.Zone(mural, "PaintZone_Mural", Rect.MinMaxRect(-14.5f, 7.5f, -5.5f, 10f), PaintColor.Yellow);

            // Buraco + ponte escondida no fim do corredor.
            PitWithBridge(room, 10f, new Vector2(1.5f, 20f));

            // Jardim depois da ponte.
            var garden = new GameObject("Garden").transform;
            garden.SetParent(room, false);
            Kit.Block(garden, "Grass", new Vector2(13f, 5f), new Vector2(4f, 9f), new Color(0.35f, 0.7f, 0.3f), -9, null, Kit.WorldMaterial);
            Kit.Prop(garden, "Tree_0", new Vector2(12.2f, 7.8f), new Vector2(1.6f, 1.6f), new Color(0.2f, 0.55f, 0.25f), circle: true, solid: true, order: 4);
            Kit.Prop(garden, "Bench", new Vector2(13.8f, 5.5f), new Vector2(0.5f, 1.6f), new Color(0.55f, 0.35f, 0.2f), solid: true);
            for (int i = 0; i < 8; i++)
                Kit.Prop(garden, $"Flower_{i}", new Vector2(11.5f + (i % 4), 1.6f + (i / 4) * 0.9f), new Vector2(0.4f, 0.4f), palette[i % palette.Length], circle: true);
            Kit.Zone(garden, "PaintZone_Garden", Rect.MinMaxRect(11f, 0.75f, 15f, 9.5f), PaintColor.Yellow);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Etapa 2: cena criada em " + ScenePath);
        }

        /// <summary>Item que desbloqueia uma lanterna colorida (círculo com brilho).</summary>
        public static LanternPickup LanternPickup(Transform parent, PaintColor color, Vector2 pos, string message)
        {
            var go = new GameObject($"LanternPickup_{color}");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.AddComponent<CircleCollider2D>().radius = 0.5f;
            GameObject visual = Kit.Block(go.transform, "Visual", pos, new Vector2(0.6f, 0.6f), color.ToColor(), 8, PlaceholderSprites.Circle);
            Kit.Glow(go.transform, color.ToColor(), 1.5f, 0.8f);
            var pickup = go.AddComponent<LanternPickup>();
            pickup.Configure(color, message);
            EditorUtils.Set(pickup, "visual", visual.transform);
            return pickup;
        }

        /// <summary>Buraco vertical em x com uma ponte escondida no meio (revelada pela luz amarela).</summary>
        public static HiddenPath PitWithBridge(Transform parent, float x, Vector2 size, float bridgeY = 0f, float bridgeHeight = 1.5f)
        {
            var root = new GameObject("Pit").transform;
            root.SetParent(parent, false);
            Color pit = new Color(0.03f, 0.03f, 0.04f);
            float top = size.y / 2f, half = bridgeHeight / 2f;
            float hTop = top - (bridgeY + half), hBottom = (bridgeY - half) + top;

            GameObject a = Kit.Block(root, "Pit_Top", new Vector2(x, bridgeY + half + hTop / 2f), new Vector2(size.x, hTop), pit, -9, null, Kit.WorldMaterial);
            GameObject b = Kit.Block(root, "Pit_Bottom", new Vector2(x, bridgeY - half - hBottom / 2f), new Vector2(size.x, hBottom), pit, -9, null, Kit.WorldMaterial);
            GameObject mid = Kit.Block(root, "Pit_Bridge", new Vector2(x, bridgeY), new Vector2(size.x, bridgeHeight), pit, -9, null, Kit.WorldMaterial);
            foreach (GameObject g in new[] { a, b, mid }) g.AddComponent<BoxCollider2D>();

            var bridge = new GameObject("HiddenBridge");
            bridge.transform.SetParent(root, false);
            bridge.transform.position = new Vector2(x, bridgeY);
            var planks = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++)
                planks[i] = Kit.Block(bridge.transform, $"Plank_{i}", new Vector2(x - size.x / 3f + i * size.x / 3f, bridgeY),
                    new Vector2(size.x / 3f * 0.85f, bridgeHeight), new Color(0.75f, 0.55f, 0.3f), -8, null, Kit.WorldMaterial)
                    .GetComponent<SpriteRenderer>();
            var hidden = bridge.AddComponent<HiddenPath>();
            hidden.Configure(new Vector2(size.x, bridgeHeight), planks, new[] { mid.GetComponent<Collider2D>() }, new Collider2D[0]);
            return hidden;
        }
    }
}
