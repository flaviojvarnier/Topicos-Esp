using System.Collections.Generic;
using System.Linq;
using Chromophobia.Core;
using Chromophobia.Lantern;
using Chromophobia.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Etapa 1/Criar Cena de Teste
    /// Cria os assets (input, ajustes), o prefab do Player com a lanterna e uma sala escura com
    /// paredes que fazem sombra. Pode rodar de novo: ajustes em Settings/ são mantidos.
    /// </summary>
    public static class Stage1Builder
    {
        public const string ScenePath = EditorUtils.Scenes + "/Test_Etapa1.unity";
        public const string PlayerPrefabPath = EditorUtils.Prefabs + "/Player.prefab";

        [MenuItem("Tools/Chromophobia/Etapa 1/Criar Cena de Teste")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            Debug.Log(ProjectCheck.Run());
            var (prefab, input) = BuildPlayerPrefab();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorUtils.Set(new GameObject("GameManager").AddComponent<GameManager>(), "input", input);

            var global = new GameObject("Global Light 2D").AddComponent<Light2D>();
            global.lightType = Light2D.LightType.Global;
            global.intensity = 0.15f;
            global.color = new Color(0.65f, 0.7f, 0.85f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            player.transform.position = new Vector2(-8f, -4f);
            CreateCamera(player.transform);
            BuildRoom();

            EditorUtils.EnsureFolder(EditorUtils.Scenes);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuild(ScenePath);
            Debug.Log("[Chromophobia] Etapa 1: cena criada em " + ScenePath);
        }

        public static (GameObject prefab, InputReader input) BuildPlayerPrefab()
        {
            var movement = EditorUtils.LoadOrCreate<MovementSettings>(EditorUtils.Settings + "/MovementSettings.asset");
            var input = EditorUtils.LoadOrCreate<InputReader>(EditorUtils.Settings + "/InputReader.asset");
            EditorUtils.Set(input, "actions", InputBuilder.GetOrCreate());

            string lanternPath = EditorUtils.Settings + "/LanternSettings.asset";
            bool isNew = AssetDatabase.LoadAssetAtPath<LanternSettings>(lanternPath) == null;
            var lanternSettings = EditorUtils.LoadOrCreate<LanternSettings>(lanternPath);
            if (isNew)
            {
                lanternSettings.blockers = LayerMask.GetMask(ProjectCheck.LayerWall);
                EditorUtility.SetDirty(lanternSettings);
            }
            AssetDatabase.SaveAssets();

            var root = new GameObject("Player") { tag = "Player" };
            var rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            root.AddComponent<CircleCollider2D>().radius = 0.35f;

            GameObject body = Block(root.transform, "Body", Vector2.zero, Vector2.one * 0.8f, new Color(0.85f, 0.78f, 0.68f), 10, PlaceholderSprites.Circle);
            var pivot = new GameObject("AimPivot").transform;
            pivot.SetParent(root.transform, false);
            Block(pivot, "Nose", new Vector2(0.45f, 0f), new Vector2(0.3f, 0.12f), Color.white, 11, PlaceholderSprites.Square);

            // Lanterna: o cone do Light2D aponta para +Y, então gira -90° para alinhar com o +X do pivô.
            var lanternGo = new GameObject("Lantern");
            lanternGo.transform.SetParent(pivot, false);
            lanternGo.transform.localPosition = new Vector3(0.35f, 0f, 0f);
            lanternGo.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
            var beam = lanternGo.AddComponent<Light2D>();
            beam.lightType = Light2D.LightType.Point;
            var lantern = lanternGo.AddComponent<LanternController>();
            EditorUtils.Set(lantern, "settings", lanternSettings);
            EditorUtils.Set(lantern, "input", input);
            EditorUtils.Set(lantern, "beam", beam);

            // Aura fraca para o Emitê nunca sumir no escuro.
            var aura = new GameObject("Aura").AddComponent<Light2D>();
            aura.transform.SetParent(root.transform, false);
            aura.lightType = Light2D.LightType.Point;
            aura.pointLightOuterRadius = 1.8f;
            aura.pointLightInnerRadius = 0.2f;
            aura.intensity = 0.35f;
            aura.falloffIntensity = 0.7f;
            aura.color = new Color(0.8f, 0.82f, 0.9f);

            var controller = root.AddComponent<PlayerController>();
            EditorUtils.Set(controller, "input", input);
            EditorUtils.Set(controller, "settings", movement);
            EditorUtils.Set(controller, "bodyVisual", body.transform);
            EditorUtils.Set(controller, "aimPivot", pivot);
            root.AddComponent<DebugOverlay>();

            EditorUtils.SetLayerRecursive(root, LayerMask.NameToLayer(ProjectCheck.LayerPlayer));
            EditorUtils.EnsureFolder(EditorUtils.Prefabs);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            Object.DestroyImmediate(root);
            return (prefab, input);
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

        private static void BuildRoom()
        {
            var room = new GameObject("Room").transform;
            Block(room, "Floor", Vector2.zero, new Vector2(30f, 20f), new Color(0.32f, 0.32f, 0.34f), -10, PlaceholderSprites.Square);
            Wall(room, "Wall_N", new Vector2(0f, 10.5f), new Vector2(31f, 1f));
            Wall(room, "Wall_S", new Vector2(0f, -10.5f), new Vector2(31f, 1f));
            Wall(room, "Wall_W", new Vector2(-15.5f, 0f), new Vector2(1f, 22f));
            Wall(room, "Wall_E", new Vector2(15.5f, 0f), new Vector2(1f, 22f));
            Wall(room, "Corridor_Top", new Vector2(4f, 1.75f), new Vector2(8f, 2f));
            Wall(room, "Corridor_Bottom", new Vector2(4f, -1.75f), new Vector2(8f, 2f));
            var pillars = new List<Vector2> { new(-9f, 5f), new(-4f, 6f), new(-10f, -1f), new(11f, 6f), new(11f, -6f) };
            for (int i = 0; i < pillars.Count; i++) Wall(room, $"Pillar_{i}", pillars[i], new Vector2(1.5f, 1.5f));
        }

        /// <summary>Bloco sólido que bloqueia luz (layer Wall + ShadowCaster2D).</summary>
        public static GameObject Wall(Transform parent, string name, Vector2 pos, Vector2 size, Color? color = null, Material mat = null)
        {
            GameObject go = Block(parent, name, pos, size, color ?? new Color(0.16f, 0.16f, 0.18f), 0, PlaceholderSprites.Square, mat);
            go.AddComponent<BoxCollider2D>();
            go.layer = LayerMask.NameToLayer(ProjectCheck.LayerWall);
            go.isStatic = true;
            go.AddComponent<ShadowCaster2D>().castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;
            return go;
        }

        public static GameObject Block(Transform parent, string name, Vector2 pos, Vector2 size, Color color, int order,
            Sprite sprite, Material mat = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            if (mat != null) sr.sharedMaterial = mat;
            return go;
        }

        public static void AddToBuild(string path)
        {
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.All(s => s.path != path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
