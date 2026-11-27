using Chromophobia.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>Tools/Chromophobia/Etapa 1/Criar Cena de Teste — sala escura para movimento e lanterna.</summary>
    public static class Stage1Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/Test_Etapa1.unity";

        [MenuItem("Tools/Chromophobia/Etapa 1/Criar Cena de Teste")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(-8f, -4f), 0.15f, new Color(0.65f, 0.7f, 0.85f));
            Kit.TestRoom();

            CharacterArt art = CharacterSprites.GetArt();
            var gallery = new GameObject("Showcase").transform;
            Showcase(gallery, "PlagueDoctor_Showcase", art.plagueDoctor, new Vector2(-5f, -4f), art.characterHeight);
            Showcase(gallery, "RealPerson_Showcase", art.realPerson, new Vector2(-3.5f, -4f), art.characterHeight);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Etapa 1: cena criada em " + ScenePath);
        }

        private static void Showcase(Transform parent, string name, Sprite sprite, Vector2 pos, float height)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Kit.CharacterBody(go.transform, sprite, height, 9);
        }
    }
}
