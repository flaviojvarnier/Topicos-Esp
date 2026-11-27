using Chromophobia.Core;
using Chromophobia.Enemies;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Chromophobia.EditorTools
{
    /// <summary>Monta Doutores da Peste e checkpoints com os sprites do CharacterArt.</summary>
    public static class EnemyBuilder
    {
        public static Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static PlagueDoctor Doctor(Transform parent, string name, Vector2[] patrol, string[] lines = null)
        {
            CharacterArt art = CharacterSprites.GetArt();
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = patrol[0];
            root.layer = LayerMask.NameToLayer(ProjectCheck.LayerEnemy);
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;
            col.isTrigger = true;

            var monster = new GameObject("Monster");
            monster.transform.SetParent(root.transform, false);
            Kit.CharacterBody(monster.transform, art.plagueDoctor, art.characterHeight, 9);
            // Olhos vermelhos que brilham no escuro.
            Light2D eyes = Kit.Glow(monster.transform, new Color(1f, 0.15f, 0.15f), 0.9f, 1.2f);
            eyes.name = "EyesGlow";
            eyes.transform.localPosition = new Vector3(0.1f, 0.55f, 0f);

            var person = new GameObject("RealPerson");
            person.transform.SetParent(root.transform, false);
            Kit.CharacterBody(person.transform, art.realPerson, art.characterHeight, 9);
            Light2D warm = Kit.Glow(person.transform, new Color(1f, 0.85f, 0.6f), 2f, 0.9f);
            warm.name = "WarmGlow";
            person.SetActive(false);

            var (bubble, text) = Bubble(root.transform);

            var doctor = root.AddComponent<PlagueDoctor>();
            doctor.Configure(patrol, monster, person, bubble, text);
            if (lines != null)
            {
                var so = new SerializedObject(doctor);
                SerializedProperty p = so.FindProperty("lines");
                p.arraySize = lines.Length;
                for (int i = 0; i < lines.Length; i++) p.GetArrayElementAtIndex(i).stringValue = lines[i];
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(doctor);
            return doctor;
        }

        /// <summary>Balão de fala em canvas de mundo acima da cabeça.</summary>
        public static (GameObject, Text) Bubble(Transform parent, string initial = "Você está bem?")
        {
            var go = new GameObject("Bubble", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(320, 70);
            rt.localScale = Vector3.one * 0.01f;
            rt.localPosition = new Vector3(0f, 1.55f, 0f);

            var bg = go.AddComponent<Image>();
            bg.sprite = PlaceholderSprites.Square;
            bg.color = new Color(1f, 0.97f, 0.9f, 0.95f);

            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(go.transform, false);
            var trt = (RectTransform)textGo.transform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(8, 4);
            trt.offsetMax = new Vector2(-8, -4);
            var text = textGo.AddComponent<Text>();
            text.font = Font;
            text.fontSize = 26;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.15f, 0.12f, 0.1f);
            text.text = initial;
            go.SetActive(false);
            return (go, text);
        }

        public static Checkpoint CheckpointLamp(Transform parent, string name, Vector2 pos, bool activeOnStart)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.AddComponent<CircleCollider2D>().radius = 1f;
            Kit.Block(go.transform, "Post", pos, new Vector2(0.3f, 0.3f), new Color(0.25f, 0.25f, 0.28f), 6);
            Light2D lamp = Kit.Glow(go.transform, new Color(1f, 0.85f, 0.6f), 3f, 0.15f);
            lamp.name = "Lamp";
            lamp.shadowsEnabled = true;
            var cp = go.AddComponent<Checkpoint>();
            EditorUtils.SetValue(cp, "activeOnStart", activeOnStart);
            EditorUtils.Set(cp, "lamp", lamp);
            return cp;
        }
    }
}
