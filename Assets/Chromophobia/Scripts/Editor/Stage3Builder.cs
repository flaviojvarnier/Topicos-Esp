using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Etapa 3/Criar Cena de Teste — dois Doutores patrulhando, dois checkpoints.
    /// Olhar para eles enche a ansiedade; agachar reduz; facho concentrado revela a pessoa real.
    /// </summary>
    public static class Stage3Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/Test_Etapa3.unity";

        [MenuItem("Tools/Chromophobia/Etapa 3/Criar Cena de Teste")]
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
            Kit.TestRoom(Kit.WorldMaterial, new Color(0.62f, 0.5f, 0.38f));

            var gameplay = new GameObject("Gameplay").transform;
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Start", new Vector2(-8f, -4f), true);
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_East", new Vector2(12f, 0f), false);

            EnemyBuilder.Doctor(gameplay, "Doctor_North", new[]
            {
                new Vector2(-12f, 3f), new Vector2(-2f, 3f), new Vector2(-2f, 8f), new Vector2(-12f, 8f)
            });
            EnemyBuilder.Doctor(gameplay, "Doctor_South", new[]
            {
                new Vector2(1f, -4.3f), new Vector2(13f, -4.3f), new Vector2(13f, -8.5f), new Vector2(1f, -8.5f)
            });

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Etapa 3: cena criada em " + ScenePath);
        }
    }
}
