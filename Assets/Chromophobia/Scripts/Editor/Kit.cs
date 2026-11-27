using System.Collections.Generic;
using System.Linq;
using Chromophobia.Core;
using Chromophobia.Lantern;
using Chromophobia.Paint;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Chromophobia.EditorTools
{
    /// <summary>Peças reutilizáveis para montar cenas por código.</summary>
    public static class Kit
    {
        public static readonly Color FloorGrey = new Color(0.32f, 0.32f, 0.34f);
        public static readonly Color WallGrey = new Color(0.16f, 0.16f, 0.18f);
        public const string DesaturateShader = "Chromophobia/Sprite-Lit-Desaturate";

        // --- Assets compartilhados -------------------------------------------------------

        /// <summary>Material do "mundo": cinza até ser pintado.</summary>
        public static Material WorldMaterial
        {
            get
            {
                const string path = EditorUtils.Root + "/Art/Materials/M_World.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat != null) return mat;
                EditorUtils.EnsureFolder(EditorUtils.Root + "/Art/Materials");
                mat = new Material(Shader.Find(DesaturateShader)) { name = "M_World" };
                AssetDatabase.CreateAsset(mat, path);
                return mat;
            }
        }

        /// <summary>Filtros da lanterna na ordem das teclas 1, 2, 3.</summary>
        public static LanternColorDefinition[] LanternColors() => new[]
        {
            LanternColor("White", PaintColor.White, "Branca", new Color(1f, 0.95f, 0.85f)),
            LanternColor("Yellow", PaintColor.Yellow, "Amarela", new Color(1f, 0.85f, 0.3f)),
            LanternColor("Blue", PaintColor.Blue, "Azul", new Color(0.35f, 0.55f, 1f)),
        };

        private static LanternColorDefinition LanternColor(string file, PaintColor c, string display, Color light)
        {
            string path = $"{EditorUtils.Settings}/LanternColors/LanternColor_{file}.asset";
            bool isNew = AssetDatabase.LoadAssetAtPath<LanternColorDefinition>(path) == null;
            var def = EditorUtils.LoadOrCreate<LanternColorDefinition>(path);
            if (isNew)
            {
                def.paintColor = c;
                def.displayName = display;
                def.lightColor = light;
                EditorUtility.SetDirty(def);
            }
            return def;
        }

        // --- Cena base -----------------------------------------------------------------------

        /// <summary>Cena nova com GameManager, luz global, jogador e câmera.</summary>
        public static (Scene scene, GameObject player) BaseScene(Vector2 playerPos, float ambient, Color ambientColor, string title = "", int music = 0)
        {
            var (prefab, input) = PlayerBuilder.Build();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorUtils.Set(new GameObject("GameManager").AddComponent<GameManager>(), "input", input);

            var global = new GameObject("Global Light 2D").AddComponent<Light2D>();
            global.lightType = Light2D.LightType.Global;
            global.intensity = ambient;
            global.color = ambientColor;

            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            player.transform.position = playerPos;
            CreateCamera(player.transform);

            var hud = (GameObject)PrefabUtility.InstantiatePrefab(UIBuilder.BuildHud(), scene);
            EditorUtils.SetValue(hud.GetComponent<Chromophobia.UI.HUD>(), "levelTitle", title);
            UIBuilder.EventSystem();
            MenuBuilder.AddMusicCue(music);
            return (scene, player);
        }

        public static void Save(Scene scene, string path)
        {
            EditorUtils.EnsureFolder(EditorUtils.Scenes);
            EditorSceneManager.SaveScene(scene, path);
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.All(s => s.path != path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
        }

        public static Camera CreateCamera(Transform target)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.04f, 0.05f);
            go.AddComponent<UniversalAdditionalCameraData>();
            go.AddComponent<AudioListener>();
            go.transform.position = new Vector3(target.position.x, target.position.y, -10f);
            EditorUtils.Set(go.AddComponent<CameraFollow2D>(), "target", target);
            return cam;
        }

        public static void CameraBounds(Rect r)
        {
            var cam = Object.FindFirstObjectByType<CameraFollow2D>();
            if (cam == null) return;
            EditorUtils.SetValue(cam, "useBounds", true);
            EditorUtils.SetValue(cam, "worldBounds", r);
        }

        public static ColorMaskManager ColorMask(Rect bounds)
        {
            var mgr = new GameObject("ColorMask").AddComponent<ColorMaskManager>();
            EditorUtils.SetValue(mgr, "worldBounds", bounds);
            return mgr;
        }

        // --- Blocos ----------------------------------------------------------------------------

        public static GameObject Block(Transform parent, string name, Vector2 pos, Vector2 size, Color color, int order,
            Sprite sprite = null, Material mat = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite != null ? sprite : PlaceholderSprites.Square;
            sr.color = color;
            sr.sortingOrder = order;
            if (mat != null) sr.sharedMaterial = mat;
            return go;
        }

        /// <summary>Bloco sólido que bloqueia a luz (layer Wall + sombra).</summary>
        public static GameObject Wall(Transform parent, string name, Vector2 pos, Vector2 size, Color? color = null, Material mat = null)
        {
            GameObject go = Block(parent, name, pos, size, color ?? WallGrey, 0, null, mat);
            go.AddComponent<BoxCollider2D>();
            go.layer = LayerMask.NameToLayer(ProjectCheck.LayerWall);
            go.isStatic = true;
            go.AddComponent<ShadowCaster2D>().castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;
            return go;
        }

        /// <summary>Objeto com a cor "real" que fica cinza até a área ser pintada.</summary>
        public static GameObject Prop(Transform parent, string name, Vector2 pos, Vector2 size, Color realColor,
            bool circle = false, bool solid = false, int order = 2)
        {
            GameObject go = Block(parent, name, pos, size, realColor, order, circle ? PlaceholderSprites.Circle : null, WorldMaterial);
            if (solid)
            {
                go.AddComponent<BoxCollider2D>();
                go.layer = LayerMask.NameToLayer(ProjectCheck.LayerWall);
                go.AddComponent<ShadowCaster2D>().castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;
            }
            return go;
        }

        public static PaintZone Zone(Transform parent, string name, Rect rect, PaintColor color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = rect.center;
            var zone = go.AddComponent<PaintZone>();
            zone.Configure(rect.size, color);
            EditorUtility.SetDirty(zone);
            return zone;
        }

        public static Light2D Glow(Transform parent, Color color, float radius, float intensity)
        {
            var light = new GameObject("Glow").AddComponent<Light2D>();
            light.transform.SetParent(parent, false);
            light.lightType = Light2D.LightType.Point;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = 0.1f;
            light.intensity = intensity;
            light.color = color;
            light.shadowsEnabled = false;
            return light;
        }

        /// <summary>Personagem: filho "Body" com o sprite, pés na base do colisor (raio 0.35).</summary>
        public static GameObject CharacterBody(Transform parent, Sprite sprite, float height, int order)
        {
            var go = new GameObject("Body");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, -0.35f, 0f);
            go.transform.localScale = Vector3.one * CharacterSprites.ScaleFor(sprite, height);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return go;
        }

        /// <summary>Sala de teste 30×20 com corredor e pilares.</summary>
        public static Transform TestRoom(Material floorMat = null, Color? floorColor = null)
        {
            var room = new GameObject("Room").transform;
            Block(room, "Floor", Vector2.zero, new Vector2(30f, 20f), floorColor ?? FloorGrey, -10, null, floorMat);
            Material m = floorMat;
            Wall(room, "Wall_N", new Vector2(0f, 10.5f), new Vector2(31f, 1f), null, m);
            Wall(room, "Wall_S", new Vector2(0f, -10.5f), new Vector2(31f, 1f), null, m);
            Wall(room, "Wall_W", new Vector2(-15.5f, 0f), new Vector2(1f, 22f), null, m);
            Wall(room, "Wall_E", new Vector2(15.5f, 0f), new Vector2(1f, 22f), null, m);
            Wall(room, "Corridor_Top", new Vector2(4f, 1.75f), new Vector2(8f, 2f), null, m);
            Wall(room, "Corridor_Bottom", new Vector2(4f, -1.75f), new Vector2(8f, 2f), null, m);
            Vector2[] pillars = { new(-9f, 5f), new(-4f, 6f), new(-10f, -1f), new(11f, 6f), new(11f, -6f) };
            for (int i = 0; i < pillars.Length; i++) Wall(room, $"Pillar_{i}", pillars[i], new Vector2(1.5f, 1.5f), null, m);
            return room;
        }
    }
}
