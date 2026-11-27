using System.Collections.Generic;
using System.Linq;
using Chromophobia.Core;
using Chromophobia.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chromophobia.EditorTools
{
    /// <summary>Tools/Chromophobia/Fases/Menu Inicial — título, Jogar/Sair e controles. Também ordena o Build Settings.</summary>
    public static class MenuBuilder
    {
        public const string ScenePath = EditorUtils.Scenes + "/" + GameFlow.Menu + ".unity";
        public const string MusicPath = EditorUtils.Root + "/Resources/MusicTracks.asset";

        [MenuItem("Tools/Chromophobia/Fases/Menu Inicial")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            BuildOrder();
            EditorSceneManager.OpenScene(ScenePath);
        }

        /// <summary>Asset das músicas (arraste suas faixas nele).</summary>
        public static MusicTracks Music() => EditorUtils.LoadOrCreate<MusicTracks>(MusicPath);

        public static void AddMusicCue(int track)
        {
            Music();
            var cue = new GameObject("MusicCue").AddComponent<MusicCue>();
            cue.Configure(track);
            EditorUtility.SetDirty(cue);
        }

        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EndBuilder.Camera(new Color(0.06f, 0.06f, 0.07f));
            UIBuilder.EventSystem();
            AddMusicCue(0);

            GameObject canvas = UIBuilder.Canvas("MenuCanvas", 0);
            var menu = canvas.AddComponent<MainMenu>();

            // Formas cinzas com uma única amarela: o tema numa imagem.
            var rng = new System.Random(5);
            for (int i = 0; i < 14; i++)
            {
                bool yellow = i == 9;
                Image img = UIBuilder.Img(canvas.transform, $"Shape_{i}", i % 2 == 0 ? PlaceholderSprites.Circle : PlaceholderSprites.Square,
                    yellow ? new Color(1f, 0.8f, 0.25f, 0.9f) : new Color(0.25f, 0.25f, 0.27f, 0.6f));
                var a = new Vector2((float)rng.NextDouble(), (float)rng.NextDouble());
                float s = 60 + rng.Next(170);
                UIBuilder.Place(img.rectTransform, a, a, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(s, s));
                img.rectTransform.localRotation = Quaternion.Euler(0, 0, rng.Next(90));
                img.raycastTarget = false;
            }

            UIBuilder.Txt(canvas.transform, "Title", "CHROMOPHOBIA", 110, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 260), new Vector2(1600, 160));
            UIBuilder.Txt(canvas.transform, "Subtitle", "Emitê só vê monstros. Talvez sejam só pessoas.", 32, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 165), new Vector2(1600, 60));

            UnityEventTools.AddPersistentListener(UIBuilder.Button(canvas.transform, "Play", "Jogar", new Vector2(0, 30)).onClick, menu.OnPlay);
            UnityEventTools.AddPersistentListener(UIBuilder.Button(canvas.transform, "Quit", "Sair", new Vector2(0, -60)).onClick, menu.OnQuit);

            UIBuilder.Txt(canvas.transform, "Controls",
                "WASD mover · Shift correr · C abaixar a cabeça · Mouse mirar\n" +
                "Clique esquerdo lanterna · Segurar direito facho concentrado · 1-3 / roda cor · Esc pausa",
                24, TextAnchor.MiddleCenter, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0, 60), new Vector2(1700, 90));

            Image fade = UIBuilder.Img(canvas.transform, "Fade", PlaceholderSprites.Square, Color.black);
            UIBuilder.Stretch(fade.rectTransform);
            EditorUtils.Set(menu, "fade", fade);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Menu criado em " + ScenePath);
        }

        /// <summary>Menu, Fase 1, Fase 2, Fim e depois as cenas de teste.</summary>
        public static void BuildOrder()
        {
            var order = new List<string>
            {
                ScenePath, Level1Builder.ScenePath, Level2Builder.ScenePath, EndBuilder.ScenePath
            };
            var scenes = order.Where(p => AssetDatabase.LoadAssetAtPath<SceneAsset>(p) != null)
                .Select(p => new EditorBuildSettingsScene(p, true)).ToList();
            foreach (string guid in AssetDatabase.FindAssets("t:Scene Test_", new[] { EditorUtils.Scenes }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (scenes.All(s => s.path != p)) scenes.Add(new EditorBuildSettingsScene(p, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("[Chromophobia] Build Settings: " + string.Join(", ", scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))));
        }
    }
}
