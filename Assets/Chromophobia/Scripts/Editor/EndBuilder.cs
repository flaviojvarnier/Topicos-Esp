using Chromophobia.Core;
using Chromophobia.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chromophobia.EditorTools
{
    /// <summary>Tools/Chromophobia/Fases/Tela Final — fundo colorido, texto de encerramento e botões.</summary>
    public static class EndBuilder
    {
        public const string ScenePath = EditorUtils.Scenes + "/" + GameFlow.End + ".unity";

        [MenuItem("Tools/Chromophobia/Fases/Tela Final")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera(new Color(0.98f, 0.88f, 0.62f));
            UIBuilder.EventSystem();
            MenuBuilder.AddMusicCue(1);

            GameObject canvas = UIBuilder.Canvas("EndCanvas", 0);
            var end = canvas.AddComponent<EndScreen>();
            var group = canvas.AddComponent<CanvasGroup>();

            // Formas coloridas ao fundo: o mundo inteiro de volta.
            Color[] palette = { new(0.95f, 0.35f, 0.35f), new(1f, 0.8f, 0.25f), new(0.35f, 0.55f, 1f), new(0.4f, 0.8f, 0.45f), new(0.75f, 0.45f, 0.95f) };
            var rng = new System.Random(7);
            for (int i = 0; i < 16; i++)
            {
                Image img = UIBuilder.Img(canvas.transform, $"Bloom_{i}", PlaceholderSprites.Circle, palette[i % palette.Length] * new Color(1, 1, 1, 0.5f));
                var a = new Vector2((float)rng.NextDouble(), (float)rng.NextDouble());
                float s = 80 + rng.Next(220);
                UIBuilder.Place(img.rectTransform, a, a, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(s, s));
                img.raycastTarget = false;
            }

            Text title = UIBuilder.Txt(canvas.transform, "Title", "Fim", 96, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 300), new Vector2(1400, 140));
            title.color = new Color(0.15f, 0.12f, 0.1f);
            Text body = UIBuilder.Txt(canvas.transform, "Body",
                "Emitê abriu a janela. A cidade continuava lá fora — mas agora tinha cor.\n\n" +
                "Os monstros eram só pessoas. E algumas delas estavam esperando por ele.",
                36, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 70), new Vector2(1300, 300));
            body.color = new Color(0.2f, 0.16f, 0.12f);
            Text stats = UIBuilder.Txt(canvas.transform, "Stats", "", 28, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(1000, 50));
            stats.color = new Color(0.3f, 0.25f, 0.2f);

            UnityEventTools.AddPersistentListener(UIBuilder.Button(canvas.transform, "Menu", "Menu inicial", new Vector2(0, -230)).onClick, end.OnMenu);
            UnityEventTools.AddPersistentListener(UIBuilder.Button(canvas.transform, "Quit", "Sair", new Vector2(0, -320)).onClick, end.OnQuit);

            EditorUtils.Set(end, "statsText", stats);
            EditorUtils.Set(end, "group", group);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Tela final criada em " + ScenePath);
        }

        public static void Camera(Color background)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            go.AddComponent<UniversalAdditionalCameraData>();
            go.AddComponent<AudioListener>();
            go.transform.position = new Vector3(0f, 0f, -10f);
        }
    }
}
