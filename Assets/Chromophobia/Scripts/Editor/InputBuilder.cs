using System.IO;
using Chromophobia.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Gera ChromophobiaControls.inputactions (teclado + mouse). Depois de criado, pode ser editado
    /// no editor de Input Actions; só é recriado se faltar alguma ação.
    /// </summary>
    public static class InputBuilder
    {
        public const string AssetPath = EditorUtils.InputFolder + "/ChromophobiaControls.inputactions";
        private const string Scheme = "Keyboard&Mouse";

        public static InputActionAsset GetOrCreate()
        {
            var existing = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);
            if (existing != null && HasAll(existing)) return existing;

            EditorUtils.EnsureFolder(EditorUtils.InputFolder);
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "ChromophobiaControls";
            asset.AddControlScheme(Scheme).WithRequiredDevice("<Keyboard>").WithRequiredDevice("<Mouse>");
            InputActionMap map = asset.AddActionMap(InputReader.MapName);

            InputAction move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w", Scheme).With("Down", "<Keyboard>/s", Scheme)
                .With("Left", "<Keyboard>/a", Scheme).With("Right", "<Keyboard>/d", Scheme);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow", Scheme).With("Down", "<Keyboard>/downArrow", Scheme)
                .With("Left", "<Keyboard>/leftArrow", Scheme).With("Right", "<Keyboard>/rightArrow", Scheme);

            map.AddAction("Aim", InputActionType.Value, "<Mouse>/position", groups: Scheme, expectedControlLayout: "Vector2");
            Button(map, "Run", "<Keyboard>/leftShift");
            Button(map, "Crouch", "<Keyboard>/c").AddBinding("<Keyboard>/leftCtrl", groups: Scheme);
            Button(map, "ToggleLantern", "<Mouse>/leftButton");
            Button(map, "Focus", "<Mouse>/rightButton");
            Button(map, "Pause", "<Keyboard>/escape");
            map.AddAction("CycleColor", InputActionType.Value, "<Mouse>/scroll/y", groups: Scheme, expectedControlLayout: "Axis");
            for (int i = 1; i <= 3; i++) Button(map, "Color" + i, $"<Keyboard>/{i}");

            File.WriteAllText(AssetPath, asset.ToJson());
            Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);
        }

        private static InputAction Button(InputActionMap map, string name, string path)
        {
            InputAction a = map.AddAction(name, InputActionType.Button);
            a.AddBinding(path, groups: Scheme);
            return a;
        }

        private static bool HasAll(InputActionAsset asset)
        {
            foreach (string a in InputReader.RequiredActions)
                if (asset.FindAction($"{InputReader.MapName}/{a}") == null) return false;
            return true;
        }
    }
}
