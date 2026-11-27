using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>Tools/Chromophobia/Etapa 4/Criar Cena de Teste — itens e HUD (sala da Etapa 3 + velas, frascos, óleo, fragmentos).</summary>
    public static class Stage4Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/Test_Etapa4.unity";

        [MenuItem("Tools/Chromophobia/Etapa 4/Criar Cena de Teste")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(-8f, -4f), 0.2f, new Color(0.65f, 0.7f, 0.85f), "Etapa 4\n<size=30>Itens e HUD</size>");
            Kit.ColorMask(new Rect(-16f, -11f, 32f, 22f));
            Kit.TestRoom(Kit.WorldMaterial, new Color(0.62f, 0.5f, 0.38f));

            var gameplay = new GameObject("Gameplay").transform;
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Start", new Vector2(-8f, -4f), true);
            EnemyBuilder.Doctor(gameplay, "Doctor_North", new[] { new Vector2(-12f, 3f), new Vector2(-2f, 3f), new Vector2(-2f, 8f), new Vector2(-12f, 8f) });

            var items = new GameObject("Items").transform;
            ItemBuilder.Candle(items, new Vector2(-6f, -6f));
            ItemBuilder.Flask(items, new Vector2(-12f, -8f));
            ItemBuilder.Oil(items, new Vector2(8f, -7f));
            ItemBuilder.Fragment(items, "T1", "Uma foto", "Eu, criança, com tinta até os cotovelos.", new Vector2(-13f, 0.5f));
            ItemBuilder.Fragment(items, "T2", "Uma carta", "\"Seus desenhos fazem falta aqui.\" — Mãe", new Vector2(13f, 8f));

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Etapa 4: cena criada em " + ScenePath);
        }
    }
}
