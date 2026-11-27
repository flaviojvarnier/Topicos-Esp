using System.IO;
using UnityEditor;
using UnityEngine;

namespace Chromophobia.EditorTools
{
    /// <summary>Caminhos e utilitários comuns dos builders.</summary>
    public static class EditorUtils
    {
        public const string Root = "Assets/Chromophobia";
        public const string Placeholders = Root + "/Art/Placeholders";
        public const string Settings = Root + "/Settings";
        public const string InputFolder = Root + "/Input";
        public const string Prefabs = Root + "/Prefabs";
        public const string Scenes = Root + "/Scenes";

        public static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Carrega o asset ou cria se não existir. Assets existentes mantêm seus ajustes.</summary>
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>Atribui um campo [SerializeField] privado (referência).</summary>
        public static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[Chromophobia] Campo '{field}' não existe em {target.GetType().Name}."); return; }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Atribui float / int / bool / string / Vector2 / Color / Rect / enum.</summary>
        public static void SetValue(Object target, string field, object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[Chromophobia] Campo '{field}' não existe em {target.GetType().Name}."); return; }
            switch (value)
            {
                case float f: p.floatValue = f; break;
                case int i: p.intValue = i; break;
                case bool b: p.boolValue = b; break;
                case string s: p.stringValue = s; break;
                case Vector2 v: p.vector2Value = v; break;
                case Color c: p.colorValue = c; break;
                case Rect r: p.rectValue = r; break;
                case System.Enum e: p.intValue = System.Convert.ToInt32(e); break;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetLayerRecursive(GameObject go, int layer)
        {
            if (layer < 0) return;
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayerRecursive(c.gameObject, layer);
        }
    }
}
