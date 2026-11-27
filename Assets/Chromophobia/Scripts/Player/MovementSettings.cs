using UnityEngine;

namespace Chromophobia.Player
{
    /// <summary>Velocidades do Emitê. Assets > Create > Chromophobia > Movement Settings.</summary>
    [CreateAssetMenu(fileName = "MovementSettings", menuName = "Chromophobia/Movement Settings")]
    public class MovementSettings : ScriptableObject
    {
        [Min(0f)] public float walkSpeed = 3f;
        [Min(0f)] public float runSpeed = 5f;
        [Tooltip("Agachado = cabeça baixa: anda devagar e ganha menos ansiedade perto dos Doutores.")]
        [Min(0f)] public float crouchSpeed = 1.6f;
        [Min(0.01f)] public float acceleration = 30f;
        [Min(0.01f)] public float deceleration = 40f;
        [Tooltip("Escala visual do corpo ao agachar (feedback placeholder).")]
        [Range(0.3f, 1f)] public float crouchVisualScale = 0.75f;
    }
}
