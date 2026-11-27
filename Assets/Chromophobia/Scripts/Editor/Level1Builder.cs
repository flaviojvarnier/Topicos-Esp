using Chromophobia.Core;
using Chromophobia.Paint;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Fases/Fase 1 - Rua
    /// Rua monocromática (~72 × 16), da esquerda para a direita:
    ///   A. Casa do Emitê, primeiro Doutor (aprender a desviar o olhar / abaixar a cabeça), vela, Fragmento 1.
    ///   B. Lanterna Amarela no meio da rua e a floricultura (zona amarela).
    ///   C. Buraco de obra com ponte escondida (amarelo), Fragmento 2.
    ///   D. Lanterna Azul e banca azul (zona azul), Doutor que a luz azul desacelera.
    ///   E. Porta verde: projetor amarelo + facho azul na gema. Fragmento 3 e saída.
    /// </summary>
    public static class Level1Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/" + GameFlow.Level1 + ".unity";
        public static readonly Rect Area = Rect.MinMaxRect(-1f, -8f, 71f, 8f);

        [MenuItem("Tools/Chromophobia/Fases/Fase 1 - Rua")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(2f, 3.5f), 0.12f, new Color(0.6f, 0.65f, 0.8f),
                "Fase 1 — A Rua\n<size=30>Tudo está cinza. Todos parecem monstros.</size>");
            Kit.ColorMask(new Rect(Area.xMin - 1f, Area.yMin - 1f, Area.width + 2f, Area.height + 2f));
            Kit.CameraBounds(Area);

            var level = new GameObject("Level").transform;
            LevelKit.Bounds(level, Area);
            Ground();
            Buildings(level);

            var props = Child(level, "Props");
            var gameplay = Child(level, "Gameplay");
            var items = Child(level, "Items");

            // --- A: casa do Emitê ------------------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Home", new Vector2(3f, 3.5f), true);
            Kit.Prop(props, "HomeDoor", new Vector2(2f, 4.8f), new Vector2(1.2f, 0.4f), new Color(0.55f, 0.35f, 0.2f));
            LevelKit.Hint(gameplay, "Hint_Start", Rect.MinMaxRect(0f, 2f, 6f, 5f),
                "Clique esquerdo: lanterna.  Segure C: abaixar a cabeça.  Olhar para os \"monstros\" aumenta a ansiedade.");
            LevelKit.Car(props, "Car_Red", new Vector2(10f, -1.2f), new Color(0.8f, 0.2f, 0.2f));
            EnemyBuilder.Doctor(gameplay, "Doctor_A", new[] { new Vector2(8f, 3.5f), new Vector2(16f, 3.5f) });
            LevelKit.Hint(gameplay, "Hint_Reveal", Rect.MinMaxRect(6f, -2.5f, 9f, 5f),
                "Segure o botão direito sobre eles: o facho concentrado mostra o que realmente são.");
            ItemBuilder.Candle(items, new Vector2(6f, -3.8f));
            ItemBuilder.Fragment(items, "F1", "Uma foto", "Eu, criança, com tinta até os cotovelos. Mamãe ria.", new Vector2(11f, 6.5f));

            // --- B: Lanterna Amarela e floricultura ---------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Florist", new Vector2(19f, -3.5f), false);
            Stage2Builder.LanternPickup(items, PaintColor.Yellow, new Vector2(22f, 0f),
                "Lanterna Amarela! Aponte para o cinza e a cor volta. (tecla 2 / roda do mouse)");
            var florist = Child(props, "Florist");
            for (int i = 0; i < 4; i++)
                Kit.Prop(florist, $"Awning_{i}", new Vector2(25f + i * 2f, 5.3f), new Vector2(1.9f, 0.6f),
                    i % 2 == 0 ? new Color(0.9f, 0.25f, 0.3f) : Color.white, order: 3);
            LevelKit.Flowers(florist, "Flower", Rect.MinMaxRect(24.5f, 2.8f, 31.5f, 4.8f), 22, 11);
            Kit.Zone(florist, "PaintZone_Florist", Rect.MinMaxRect(24f, 2.5f, 32f, 6f), PaintColor.Yellow);
            EnemyBuilder.Doctor(gameplay, "Doctor_B", new[] { new Vector2(26f, -1f), new Vector2(34f, -1f), new Vector2(34f, -3.8f), new Vector2(26f, -3.8f) });
            ItemBuilder.Flask(items, new Vector2(30f, -3.8f));

            // --- C: buraco de obra com ponte escondida ------------------------------------------
            LevelKit.Hint(gameplay, "Hint_Pit", Rect.MinMaxRect(34.5f, -5f, 36.5f, 5f),
                "Um buraco no caminho... a luz amarela revela o que está escondido.");
            Stage2Builder.PitWithBridge(level, 38f, new Vector2(2f, 16f), 0f, 2f);
            ItemBuilder.Fragment(items, "F2", "Uma carta", "\"Filho, seus desenhos fazem falta na geladeira.\" — Mãe", new Vector2(35f, -6.5f));

            // --- D: Lanterna Azul e banca de jornal ------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Blue", new Vector2(41f, 3.5f), false);
            Stage2Builder.LanternPickup(items, PaintColor.Blue, new Vector2(42.5f, -3.5f),
                "Lanterna Azul! Pinta o que é azul e deixa os \"monstros\" lentos. (tecla 3 / roda do mouse)");
            var stand = Child(props, "Newsstand");
            Kit.Prop(stand, "Awning", new Vector2(49f, -2.4f), new Vector2(6f, 0.5f), new Color(0.2f, 0.35f, 0.85f), order: 3);
            Color[] mags = { new(0.3f, 0.5f, 0.95f), new(0.95f, 0.95f, 1f), new(0.4f, 0.75f, 0.95f), new(0.15f, 0.25f, 0.7f) };
            for (int i = 0; i < 10; i++)
                Kit.Prop(stand, $"Magazine_{i}", new Vector2(46.6f + (i % 5) * 1.1f, -3.4f - (i / 5) * 0.8f), new Vector2(0.7f, 0.55f), mags[i % mags.Length]);
            Kit.Zone(stand, "PaintZone_Newsstand", Rect.MinMaxRect(46f, -5f, 52f, -2f), PaintColor.Blue);
            EnemyBuilder.Doctor(gameplay, "Doctor_D", new[] { new Vector2(44f, 0.5f), new Vector2(56f, 0.5f) });
            LevelKit.Car(props, "Car_Blue", new Vector2(53f, 3.2f), new Color(0.2f, 0.35f, 0.8f));
            ItemBuilder.Oil(items, new Vector2(45f, 3.5f));
            ItemBuilder.Candle(items, new Vector2(55f, -3.8f));

            // --- E: porta verde (projetor amarelo + facho azul) --------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Door", new Vector2(57f, -3.5f), false);
            Kit.Wall(props, "Barrier_N", new Vector2(62.5f, 3.5f), new Vector2(1f, 3f), new Color(0.3f, 0.3f, 0.33f), Kit.WorldMaterial);
            Kit.Wall(props, "Barrier_S", new Vector2(62.5f, -3.5f), new Vector2(1f, 3f), new Color(0.3f, 0.3f, 0.33f), Kit.WorldMaterial);
            PuzzleBuilder.Door(gameplay, "Door_Green", new Vector2(62.5f, 0f), new Vector2(1f, 4f), PaintColor.Green, new Vector2(60.5f, 0f));
            PuzzleBuilder.Projector(gameplay, "Projector_Yellow", new Vector2(58.5f, 4.2f), new Vector2(60.5f, 0f), PaintColor.Yellow, 7f, 30f);
            LevelKit.Hint(gameplay, "Hint_Door", Rect.MinMaxRect(56f, -2f, 59f, 2f),
                "A porta só abre com VERDE. O projetor já dá o amarelo... falta o azul da sua lanterna na gema.");
            ItemBuilder.Fragment(items, "F3", "Um desenho", "Um retrato de nós dois, inacabado. Eu prometi terminar.", new Vector2(66f, 3.5f));
            LevelKit.Exit(level, new Vector2(70.3f, 0f), new Vector2(1.2f, 10f), GameFlow.Level2);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Fase 1 criada em " + ScenePath);
        }

        private static Transform Child(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        private static void Ground()
        {
            Tilemap ground = LevelKit.Ground("Ground", -10);
            Tilemap marks = LevelKit.Ground("Markings", -9);
            LevelKit.Fill(ground, -1, -8, 71, 8, LevelKit.Tile("Pavement", new Color(0.5f, 0.45f, 0.42f)));
            LevelKit.Fill(ground, -1, 2, 71, 5, LevelKit.Tile("Sidewalk", new Color(0.72f, 0.66f, 0.58f)));
            LevelKit.Fill(ground, -1, -5, 71, -2, LevelKit.Tile("Sidewalk", new Color(0.72f, 0.66f, 0.58f)));
            LevelKit.Fill(ground, -1, -2, 71, 2, LevelKit.Tile("Road", new Color(0.22f, 0.22f, 0.26f)));
            Tile lane = LevelKit.Tile("LaneMark", new Color(1f, 0.85f, 0.2f));
            for (int x = 0; x < 71; x += 3) marks.SetTile(new Vector3Int(x, 0, 0), lane);
        }

        private static void Buildings(Transform level)
        {
            var b = Child(level, "Buildings");
            Color brick = new(0.6f, 0.3f, 0.25f), blue = new(0.35f, 0.45f, 0.65f), green = new(0.35f, 0.55f, 0.45f),
                  ochre = new(0.75f, 0.6f, 0.3f), lilac = new(0.6f, 0.5f, 0.7f), cream = new(0.85f, 0.8f, 0.65f);
            // Norte (beco do Fragmento 1 em x 10-12; buraco corta x 37-39).
            LevelKit.Building(b, "N_Home", -1f, 10f, 5f, 8f, brick);
            LevelKit.Building(b, "Alley_Back", 10f, 12f, 7.3f, 8f, brick);
            LevelKit.Building(b, "N_1", 12f, 24f, 5f, 8f, blue);
            LevelKit.Building(b, "N_Florist", 24f, 32f, 6f, 8f, cream);
            LevelKit.Building(b, "N_2", 32f, 37f, 5f, 8f, ochre);
            LevelKit.Building(b, "N_3", 39f, 54f, 5f, 8f, green);
            LevelKit.Building(b, "N_4", 54f, 71f, 5f, 8f, lilac);
            // Sul (nicho do Fragmento 2 em x 34-36).
            LevelKit.Building(b, "S_1", -1f, 20f, -8f, -5f, green);
            LevelKit.Building(b, "S_2", 20f, 34f, -8f, -5f, ochre);
            LevelKit.Building(b, "S_Niche_Back", 34f, 36f, -8f, -7.3f, ochre);
            LevelKit.Building(b, "S_3", 36f, 37f, -8f, -5f, lilac);
            LevelKit.Building(b, "S_4", 39f, 71f, -8f, -5f, brick);
        }
    }
}
