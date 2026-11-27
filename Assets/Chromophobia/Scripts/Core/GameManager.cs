using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chromophobia.Core
{
    public enum GameState { Playing, Paused, Breakdown }

    /// <summary>
    /// Estado global (jogando / pausado / crise de ansiedade), checkpoint e troca de cena. Um por cena.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private InputReader input;
        [Tooltip("Segundos de tela escura na crise antes de voltar ao checkpoint.")]
        [SerializeField] private float breakdownDuration = 2f;

        public GameState State { get; private set; } = GameState.Playing;
        public bool IsPlaying => State == GameState.Playing;
        public InputReader Input => input;

        public event Action<GameState> StateChanged;
        /// <summary>Ansiedade no máximo: HUD escurece a tela.</summary>
        public event Action BreakdownStarted;
        /// <summary>Jogador e inimigos voltam ao checkpoint.</summary>
        public event Action<Vector3> RespawnRequested;
        /// <summary>Troca de cena começou: HUD escurece a tela.</summary>
        public event Action TransitionStarted;

        public Vector3 CheckpointPosition { get; private set; }
        public bool HasCheckpoint { get; private set; }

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

        public void TogglePause()
        {
            if (State == GameState.Breakdown) return;
            SetState(State == GameState.Playing ? GameState.Paused : GameState.Playing);
        }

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

        /// <summary>Ansiedade no máximo: tela escura e volta ao checkpoint.</summary>
        public void Breakdown()
        {
            if (State == GameState.Breakdown) return;
            SetState(GameState.Breakdown);
            BreakdownStarted?.Invoke();
            StartCoroutine(BreakdownRoutine());
        }

        private IEnumerator BreakdownRoutine()
        {
            yield return new WaitForSecondsRealtime(breakdownDuration);
            Respawn();
        }

        public void Respawn()
        {
            SetState(GameState.Playing);
            if (HasCheckpoint) RespawnRequested?.Invoke(CheckpointPosition);
            else SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>Escurece (via HUD) e carrega outra cena.</summary>
        public void TransitionTo(string scene, float delay = 1.5f)
        {
            TransitionStarted?.Invoke();
            StartCoroutine(TransitionRoutine(scene, delay));
        }

        private IEnumerator TransitionRoutine(string scene, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(scene)) SceneManager.LoadScene(scene);
            else Debug.LogWarning($"[GameManager] Cena '{scene}' não está no Build Settings.");
        }
    }
}
