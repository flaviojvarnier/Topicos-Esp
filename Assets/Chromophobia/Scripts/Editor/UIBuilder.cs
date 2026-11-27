using System.IO;
using Chromophobia.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Chromophobia.EditorTools
{
    /// <summary>Monta o prefab do HUD (uGUI com Text legado: não precisa importar TextMeshPro) e o EventSystem.</summary>
    public static class UIBuilder
    {
        public const string HudPath = EditorUtils.Prefabs + "/HUD.prefab";
        public static Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static GameObject BuildHud()
        {
            GameObject root = Canvas("HUD", 10);
            var hud = root.AddComponent<HUD>();

            Image vignette = Img(root.transform, "Vignette", VignetteSprite, new Color(0.35f, 0.05f, 0.25f, 0f));
            Stretch(vignette.rectTransform);
            vignette.raycastTarget = false;

            // Canto superior esquerdo: barras.
            Image anxiety = Bar(root.transform, "Ansiedade", 0, new Color(0.65f, 0.25f, 0.8f));
            Image energy = Bar(root.transform, "Energia", 1, new Color(1f, 0.95f, 0.85f));
            Text color = Txt(root.transform, "LanternColor", "Lanterna Branca", 24, TextAnchor.MiddleLeft,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(70, -130), new Vector2(400, 34));
            Image swatch = Img(root.transform, "Swatch", PlaceholderSprites.Circle, Color.white);
            Place(swatch.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -130), new Vector2(30, 30));

            // Canto superior direito: fragmentos.
            Text fragments = Txt(root.transform, "Fragments", "Fragmentos 0/4", 28, TextAnchor.MiddleRight,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -30), new Vector2(400, 40));

            // Título da fase.
            Text title = Txt(root.transform, "Title", "", 60, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(1500, 200));

            // Mensagens: painel na parte de baixo.
            Image panel = Img(root.transform, "MessagePanel", PlaceholderSprites.Square, new Color(0f, 0f, 0f, 0.7f));
            Place(panel.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(1300, 150));
            Text message = Txt(panel.transform, "Message", "", 28, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            message.rectTransform.offsetMin = new Vector2(24, 12);
            message.rectTransform.offsetMax = new Vector2(-24, -12);

            // Pausa.
            Image pause = Img(root.transform, "PausePanel", PlaceholderSprites.Square, new Color(0f, 0f, 0f, 0.75f));
            Stretch(pause.rectTransform);
            Txt(pause.transform, "PauseTitle", "PAUSADO", 72, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(800, 120));
            UnityEventTools.AddPersistentListener(Button(pause.transform, "Continue", "Continuar", new Vector2(0, 10)).onClick, hud.OnContinue);
            UnityEventTools.AddPersistentListener(Button(pause.transform, "Menu", "Menu inicial", new Vector2(0, -90)).onClick, hud.OnMenu);
            pause.gameObject.SetActive(false);

            Image fade = Img(root.transform, "Fade", PlaceholderSprites.Square, Color.black);
            Stretch(fade.rectTransform);

            var so = new SerializedObject(hud);
            so.FindProperty("anxietyFill").objectReferenceValue = anxiety;
            so.FindProperty("energyFill").objectReferenceValue = energy;
            so.FindProperty("fragmentsText").objectReferenceValue = fragments;
            so.FindProperty("colorText").objectReferenceValue = color;
            so.FindProperty("colorSwatch").objectReferenceValue = swatch;
            so.FindProperty("messageText").objectReferenceValue = message;
            so.FindProperty("messagePanel").objectReferenceValue = panel.gameObject;
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("vignette").objectReferenceValue = vignette;
            so.FindProperty("fade").objectReferenceValue = fade;
            so.FindProperty("pausePanel").objectReferenceValue = pause.gameObject;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtils.EnsureFolder(EditorUtils.Prefabs);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, HudPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static void EventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        // --- Helpers -------------------------------------------------------------------------

        public static GameObject Canvas(string name, int order)
        {
            var root = new GameObject(name, typeof(RectTransform));
            var c = root.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        public static void Place(RectTransform rt, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        public static Image Img(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return img;
        }

        public static Text Txt(Transform parent, string name, string text, int size, TextAnchor align,
            Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, aMin, aMax, pivot, pos, sizeDelta);
            var t = go.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = new Color(0.93f, 0.93f, 0.93f);
            t.supportRichText = true;
            t.raycastTarget = false;
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.8f);
            sh.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        private static Image Bar(Transform parent, string label, int row, Color color)
        {
            float y = -30 - row * 46;
            Txt(parent, label + "_Label", label, 24, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(0, 1), new Vector2(30, y), new Vector2(150, 32));
            Image bg = Img(parent, label + "_Bg", PlaceholderSprites.Square, new Color(0f, 0f, 0f, 0.6f));
            Place(bg.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(170, y - 6), new Vector2(300, 20));
            Image fill = Img(bg.transform, "Fill", PlaceholderSprites.Square, color);
            Stretch(fill.rectTransform);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 1f;
            fill.raycastTarget = false;
            return fill;
        }

        public static Button Button(Transform parent, string name, string label, Vector2 pos)
        {
            Image img = Img(parent, name, PlaceholderSprites.Square, new Color(0.18f, 0.18f, 0.2f, 0.95f));
            Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(420, 72));
            var b = img.gameObject.AddComponent<Button>();
            ColorBlock cb = b.colors;
            cb.highlightedColor = new Color(0.4f, 0.36f, 0.25f);
            cb.selectedColor = cb.highlightedColor;
            b.colors = cb;
            Txt(img.transform, "Label", label, 30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            return b;
        }

        /// <summary>Vinheta: centro transparente, bordas opacas (cor vem da Image).</summary>
        public static Sprite VignetteSprite
        {
            get
            {
                string path = EditorUtils.Placeholders + "/Vignette.png";
                var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (s != null) return s;
                EditorUtils.EnsureFolder(EditorUtils.Placeholders);
                const int n = 128;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.414f;
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1f, d)) * 255f));
                }
                tex.SetPixels32(px);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType = TextureImporterType.Sprite;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
        }
    }
}
