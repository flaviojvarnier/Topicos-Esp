using Chromophobia.Core;
using Chromophobia.Paint;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Fases/Fase 2 - Apartamento
    /// Apartamento do Emitê (corredor → sala). Sem inimigos. O cenário se colore por completo conforme
    /// ele caminha até as pessoas que o esperam; ao chegar, elas falam e o jogo vai para a tela final.
    /// </summary>
    public static class Level2Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/" + GameFlow.Level2 + ".unity";
        private static readonly Rect Area = Rect.MinMaxRect(-1f, -5f, 31f, 5f);

        [MenuItem("Tools/Chromophobia/Fases/Fase 2 - Apartamento")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(1.5f, 0f), 0.12f, new Color(0.6f, 0.65f, 0.8f),
                "Fase 2 — Em casa\n<size=30>Tem alguém esperando por você.</size>", 1);
            Kit.ColorMask(new Rect(Area.xMin - 1f, Area.yMin - 1f, Area.width + 2f, Area.height + 2f));
            Kit.CameraBounds(Rect.MinMaxRect(-3f, -7f, 33f, 7f));

            var level = new GameObject("Level").transform;
            LevelKit.Bounds(level, Area);

            Tilemap floor = LevelKit.Ground("Floor", -10);
            LevelKit.Fill(floor, -1, -5, 31, 5, LevelKit.Tile("WoodFloor", new Color(0.62f, 0.45f, 0.3f)));
            LevelKit.Fill(floor, -1, -5, 9, 5, LevelKit.Tile("HallTiles", new Color(0.75f, 0.72f, 0.65f)));
            LevelKit.Fill(floor, 18, -3, 28, 3, LevelKit.Tile("Rug", new Color(0.8f, 0.35f, 0.3f)));

            // Paredes: corredor (x < 9) se abre para a sala.
            Color wall = new Color(0.8f, 0.75f, 0.65f);
            var walls = new GameObject("Walls").transform;
            walls.SetParent(level, false);
            Kit.Wall(walls, "Wall_N", new Vector2(15f, 4.75f), new Vector2(32f, 0.5f), wall, Kit.WorldMaterial);
            Kit.Wall(walls, "Wall_S", new Vector2(15f, -4.75f), new Vector2(32f, 0.5f), wall, Kit.WorldMaterial);
            Kit.Wall(walls, "Hall_N", new Vector2(4f, 3f), new Vector2(10f, 3f), wall, Kit.WorldMaterial);
            Kit.Wall(walls, "Hall_S", new Vector2(4f, -3f), new Vector2(10f, 3f), wall, Kit.WorldMaterial);

            // Decoração com cor "real".
            var props = new GameObject("Props").transform;
            props.SetParent(level, false);
            Color[] frames = { new(0.95f, 0.75f, 0.25f), new(0.9f, 0.4f, 0.3f), new(0.4f, 0.6f, 0.9f), new(0.4f, 0.8f, 0.45f) };
            for (int i = 0; i < 4; i++)
                Kit.Prop(props, $"Frame_{i}", new Vector2(1.5f + i * 2f, 1.3f), new Vector2(0.9f, 0.6f), frames[i], order: 3);
            Kit.Prop(props, "Sofa", new Vector2(13f, 3.6f), new Vector2(4f, 1f), new Color(0.3f, 0.45f, 0.8f), solid: true);
            Kit.Prop(props, "Table", new Vector2(14f, -2.5f), new Vector2(2.2f, 1.2f), new Color(0.6f, 0.42f, 0.25f), solid: true);
            Kit.Prop(props, "Cake", new Vector2(23f, 2.8f), new Vector2(0.8f, 0.8f), new Color(1f, 0.75f, 0.8f), circle: true, order: 4);
            Kit.Prop(props, "Plant", new Vector2(29.5f, 3.6f), new Vector2(1f, 1f), new Color(0.3f, 0.65f, 0.3f), circle: true, solid: true);
            Kit.Prop(props, "Easel", new Vector2(29.5f, -3.4f), new Vector2(1f, 1.4f), new Color(0.95f, 0.95f, 0.9f), solid: true);
            Kit.Prop(props, "Window", new Vector2(20f, 4.3f), new Vector2(3f, 0.4f), new Color(0.7f, 0.85f, 1f), order: 3);

            ItemBuilder.Fragment(new GameObject("Items").transform, "F4", "Um bilhete",
                "\"Te esperamos no domingo. Traga seus lápis.\"", new Vector2(14f, -1.4f));

            // Pessoas reais esperando (já na forma real) com balões.
            CharacterArt art = CharacterSprites.GetArt();
            var people = new GameObject("People").transform;
            string[] lines = { "Que bom que você veio.", "A gente sentiu sua falta.", "Quer desenhar com a gente?" };
            Vector2[] spots = { new(26f, 1.6f), new(27.5f, -0.2f), new(26f, -1.9f) };
            var bubbles = new GameObject[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                var person = new GameObject($"Person_{i}");
                person.transform.SetParent(people, false);
                person.transform.position = spots[i];
                Kit.CharacterBody(person.transform, art.realPerson, art.characterHeight, 9).GetComponent<SpriteRenderer>().flipX = true;
                Kit.Glow(person.transform, new Color(1f, 0.85f, 0.6f), 2f, 0.6f);
                bubbles[i] = EnemyBuilder.Bubble(person.transform, lines[i]).Item1;
            }

            Light2D global = null;
            foreach (Light2D l in Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None))
                if (l.lightType == Light2D.LightType.Global) global = l;
            var finale = new GameObject("FinalColorizer").AddComponent<FinalColorizer>();
            finale.Configure(1.5f, 24f, global, bubbles);
            EditorUtility.SetDirty(finale);

            EnemyBuilder.CheckpointLamp(new GameObject("Gameplay").transform, "Checkpoint_Door", new Vector2(1.5f, 0f), true);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Fase 2 criada em " + ScenePath);
        }
    }
}
