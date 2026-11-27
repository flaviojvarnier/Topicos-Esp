using System;
using UnityEngine;

namespace Chromophobia.Lantern
{
    /// <summary>Forma e brilho de um modo de facho (alimenta um Light2D do tipo Point).</summary>
    [Serializable]
    public struct BeamProfile
    {
        [Min(0.1f)] public float outerRadius;
        [Min(0f)] public float innerRadius;
        [Range(1f, 360f)] public float outerAngle;
        [Range(0f, 360f)] public float innerAngle;
        [Min(0f)] public float intensity;
        [Range(0f, 1f)] public float falloff;
        [Tooltip("Energia gasta por segundo neste modo.")]
        [Min(0f)] public float drainPerSecond;

        public static BeamProfile Lerp(BeamProfile a, BeamProfile b, float t) => new BeamProfile
        {
            outerRadius = Mathf.Lerp(a.outerRadius, b.outerRadius, t),
            innerRadius = Mathf.Lerp(a.innerRadius, b.innerRadius, t),
            outerAngle = Mathf.Lerp(a.outerAngle, b.outerAngle, t),
            innerAngle = Mathf.Lerp(a.innerAngle, b.innerAngle, t),
            intensity = Mathf.Lerp(a.intensity, b.intensity, t),
            falloff = Mathf.Lerp(a.falloff, b.falloff, t),
            drainPerSecond = Mathf.Lerp(a.drainPerSecond, b.drainPerSecond, t)
        };
    }

    /// <summary>Ajustes da lanterna. Assets > Create > Chromophobia > Lantern Settings.</summary>
    [CreateAssetMenu(fileName = "LanternSettings", menuName = "Chromophobia/Lantern Settings")]
    public class LanternSettings : ScriptableObject
    {
        [Header("Fachos")]
        public BeamProfile wide = new BeamProfile
        {
            outerRadius = 6.5f, innerRadius = 0.5f, outerAngle = 75f, innerAngle = 35f,
            intensity = 1.2f, falloff = 0.55f, drainPerSecond = 1.2f
        };
        public BeamProfile focused = new BeamProfile
        {
            outerRadius = 10f, innerRadius = 1f, outerAngle = 22f, innerAngle = 10f,
            intensity = 2f, falloff = 0.4f, drainPerSecond = 4f
        };
        [Tooltip("Velocidade da transição entre os modos.")]
        [Min(0.1f)] public float transitionSpeed = 10f;

        [Header("Luz")]
        public Color whiteLight = new Color(1f, 0.95f, 0.85f);
        public bool castShadows = true;
        [Range(0f, 1f)] public float shadowIntensity = 0.9f;

        [Header("Energia (única: lanterna e tinta)")]
        [Min(1f)] public float maxEnergy = 100f;
        [Range(0f, 1f)] public float startEnergy = 1f;
        [Tooltip("Abaixo desta fração a luz pisca.")]
        [Range(0f, 1f)] public float lowEnergy = 0.2f;
        [Min(0f)] public float flickerSpeed = 18f;
        [Range(0f, 1f)] public float flickerStrength = 0.6f;

        [Header("Detecção")]
        [Tooltip("Layers que bloqueiam o facho (paredes).")]
        public LayerMask blockers;
    }
}
