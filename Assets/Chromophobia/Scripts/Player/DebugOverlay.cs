using Chromophobia.Core;
using Chromophobia.Lantern;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chromophobia.Player
{
    /// <summary>Leitura provisória (F1 liga/desliga) até o HUD da Etapa 4.</summary>
    public class DebugOverlay : MonoBehaviour
    {
        [SerializeField] private bool show = true;

        private PlayerController player;
        private LanternController lantern;
        private GUIStyle style;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
            lantern = GetComponentInChildren<LanternController>();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) show = !show;
        }

        private void OnGUI()
        {
            if (!show) return;
            style ??= new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white } };
            GUILayout.BeginArea(new Rect(10, 10, 380, 160), GUI.skin.box);
            if (player != null)
                GUILayout.Label($"Estado: {(player.IsCrouching ? "Agachado" : player.IsRunning ? "Correndo" : "Normal")}", style);
            if (lantern != null)
            {
                GUILayout.Label($"Lanterna: {(lantern.IsOn ? (lantern.IsFocused ? "Concentrada" : "Aberta") : "Desligada")}", style);
                GUILayout.Label($"Energia: {lantern.EnergyNormalized * 100f:F0}%", style);
            }
            if (GameManager.Instance != null) GUILayout.Label($"Jogo: {GameManager.Instance.State}", style);
            GUILayout.EndArea();
        }
    }
}
