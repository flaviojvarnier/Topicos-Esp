using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chromophobia.Core
{
    public enum GameState { Playing, Paused }

    /// <summary>
    /// Estado global (jogando / pausado) e checkpoint. Um por cena.
    /// A partir da Etapa 3: reinício no checkpoint quando a ansiedade enche.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private InputReader input;

        public GameState State { get; private set; } = GameState.Playing;
        public bool IsPlaying => State == GameState.Playing;
        public InputReader Input => input;

        public event Action<GameState> StateChanged;

        // --- Checkpoint (usado na Etapa 3) ---
        public Vector3 CheckpointPosition { get; private set; }
        public bool HasCheckpoint { get; private set; }
        public event Action<Vector3> RespawnRequested;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Time.timeScale = 1f;
        }

        private void OnEnable()
        {
            if (input == null) return;
            input.Enable();
            input.PausePressed += TogglePause;
        }

        private void OnDisable()
        {
            if (input != null) input.PausePressed -= TogglePause;
        }

        private void OnDestroy()
        {
            if (Instance == this) { Instance = null; Time.timeScale = 1f; }
        }

        public void TogglePause() => SetState(State == GameState.Playing ? GameState.Paused : GameState.Playing);

        public void SetState(GameState next)
        {
            if (next == State) return;
            State = next;
            Time.timeScale = next == GameState.Paused ? 0f : 1f;
            StateChanged?.Invoke(next);
        }

        public void RegisterCheckpoint(Vector3 position)
        {
            CheckpointPosition = position;
            HasCheckpoint = true;
        }

        /// <summary>Volta jogador e inimigos ao último checkpoint (ou recarrega a cena).</summary>
        public void Respawn()
        {
            SetState(GameState.Playing);
            if (HasCheckpoint) RespawnRequested?.Invoke(CheckpointPosition);
            else SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
