using Chromophobia.Core;
using Chromophobia.Items;
using Chromophobia.Lantern;
using Chromophobia.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.EditorTools
{
    /// <summary>Cria os assets de ajuste e o prefab do Player (sprite, lanterna, aura).</summary>
    public static class PlayerBuilder
    {
        public const string PrefabPath = EditorUtils.Prefabs + "/Player.prefab";

        /// <summary>Etapas seguintes acrescentam componentes ao jogador por aqui.</summary>
        public static System.Action<GameObject, InputReader> Extend;

        public static (GameObject prefab, InputReader input) Build()
        {
            ProjectCheck.Run();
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

            CharacterArt art = CharacterSprites.GetArt();
            GameObject body = Kit.CharacterBody(root.transform, art.emite, art.characterHeight, 10);
            var pivot = new GameObject("AimPivot").transform;
            pivot.SetParent(root.transform, false);
            pivot.localPosition = new Vector3(0f, 0.35f, 0f);
            Kit.Block(pivot, "LanternBody", Vector2.zero, new Vector2(0.22f, 0.14f), new Color(0.75f, 0.7f, 0.55f), 11)
                .transform.localPosition = new Vector3(0.38f, 0f, 0f);

            // O cone do Light2D aponta para +Y: gira -90° para alinhar com o +X do pivô.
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
            var so = new SerializedObject(lantern);
            SerializedProperty colors = so.FindProperty("colors");
            LanternColorDefinition[] defs = Kit.LanternColors();
            colors.arraySize = defs.Length;
            for (int i = 0; i < defs.Length; i++) colors.GetArrayElementAtIndex(i).objectReferenceValue = defs[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            Light2D aura = Kit.Glow(root.transform, new Color(0.8f, 0.82f, 0.9f), 1.8f, 0.35f);
            aura.name = "Aura";
            aura.falloffIntensity = 0.7f;

            var controller = root.AddComponent<PlayerController>();
            EditorUtils.Set(controller, "input", input);
            EditorUtils.Set(controller, "settings", movement);
            EditorUtils.Set(controller, "bodyVisual", body.transform);
            EditorUtils.Set(controller, "aimPivot", pivot);
            root.AddComponent<PlayerAnxiety>();
            root.AddComponent<PlayerRespawn>();
            Light2D candleLight = Kit.Glow(root.transform, new Color(1f, 0.75f, 0.45f), 4f, 0.8f);
            candleLight.name = "CandleLight";
            candleLight.shadowsEnabled = true;
            EditorUtils.Set(root.AddComponent<CandleEffect>(), "candleLight", candleLight);
            EditorUtils.SetValue(root.AddComponent<DebugOverlay>(), "show", false);

            Extend?.Invoke(root, input);

            EditorUtils.SetLayerRecursive(root, LayerMask.NameToLayer(ProjectCheck.LayerPlayer));
            EditorUtils.EnsureFolder(EditorUtils.Prefabs);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return (prefab, input);
        }
    }
}
