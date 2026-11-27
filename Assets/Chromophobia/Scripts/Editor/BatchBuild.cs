using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Recria todas as cenas. Menu: Tools/Chromophobia/Construir Tudo.
    /// Linha de comando: Unity -batchmode -quit -projectPath . -executeMethod Chromophobia.EditorTools.BatchBuild.All
    /// </summary>
    public static class BatchBuild
    {
        [MenuItem("Tools/Chromophobia/Construir Tudo", priority = 0)]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            All();
            EditorUtility.DisplayDialog("Chromophobia", "Todas as cenas foram recriadas.", "OK");
        }

        public static void All()
        {
            Debug.Log(ProjectCheck.Run());
            Stage1Builder.Build();
            Stage2Builder.Build();
            Stage3Builder.Build();
            Stage4Builder.Build();
            Level1Builder.Build();
            Level2Builder.Build();
            EndBuilder.Build();
            MenuBuilder.Build();
            MenuBuilder.BuildOrder();
        }
    }
}
