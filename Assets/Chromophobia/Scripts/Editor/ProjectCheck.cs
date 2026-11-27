using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.EditorTools
{
    /// <summary>Tools/Chromophobia/Verificar Projeto — Input, URP 2D e layers do jogo.</summary>
    public static class ProjectCheck
    {
        public const string LayerPlayer = "Player";
        public const string LayerWall = "Wall";
        public const string LayerEnemy = "Enemy";
        private static readonly string[] Layers = { LayerPlayer, LayerWall, LayerEnemy };

        [MenuItem("Tools/Chromophobia/Verificar Projeto")]
        public static void FromMenu()
        {
            string r = Run();
            Debug.Log(r);
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("Chromophobia", r, "OK");
        }

        public static string Run()
        {
            var sb = new StringBuilder("[Chromophobia] Verificação\n");

            Object[] ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            SerializedProperty input = ps.Length > 0 ? new SerializedObject(ps[0]).FindProperty("activeInputHandler") : null;
            sb.AppendLine(input != null && input.intValue != 0 ? "• Input System ✔" : "• Input System ✖ (Project Settings > Player > Active Input Handling)");

            RenderPipelineAsset rp = QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline : GraphicsSettings.defaultRenderPipeline;
            bool is2D = false;
            if (rp is UniversalRenderPipelineAsset urp)
            {
                SerializedProperty list = new SerializedObject(urp).FindProperty("m_RendererDataList");
                is2D = list != null && list.arraySize > 0 && list.GetArrayElementAtIndex(0).objectReferenceValue is Renderer2DData;
            }
            sb.AppendLine(is2D ? "• URP 2D ✔" : "• URP 2D ✖");

            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tags.FindProperty("layers");
            foreach (string l in Layers)
            {
                if (LayerMask.NameToLayer(l) >= 0) continue;
                for (int i = 8; i < layers.arraySize; i++)
                {
                    SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                    if (!string.IsNullOrEmpty(slot.stringValue)) continue;
                    slot.stringValue = l;
                    break;
                }
            }
            tags.ApplyModifiedPropertiesWithoutUndo();
            sb.AppendLine("• Layers: " + string.Join(", ", Layers) + " ✔");

            Shader shader = Shader.Find(Kit.DesaturateShader);
            bool shaderOk = shader != null && !ShaderUtil.ShaderHasError(shader);
            sb.AppendLine(shaderOk ? "• Shader de cor ✔" : "• Shader de cor ✖");
            return sb.ToString();
        }
    }
}
