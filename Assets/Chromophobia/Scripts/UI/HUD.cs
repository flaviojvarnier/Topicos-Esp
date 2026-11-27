using Chromophobia.Core;
using Chromophobia.Lantern;
using Chromophobia.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Chromophobia.UI
{
    /// <summary>
    /// HUD: barra de ansiedade, barra de energia, contador de fragmentos, cor da lanterna,
    /// mensagens, título da fase, vinheta de ansiedade, tela escura (crise / troca de cena) e pausa.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        [SerializeField] private Image anxietyFill;
        [SerializeField] private Image energyFill;
        [SerializeField] private Text fragmentsText;
        [SerializeField] private Text colorText;
        [SerializeField] private Image colorSwatch;
        [SerializeField] private Text messageText;
        [SerializeField] private GameObject messagePanel;
        [SerializeField] private Text titleText;
        [SerializeField] private Image vignette;
        [SerializeField] private Image fade;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private float messageSeconds = 5f;

        /// <summary>Título mostrado ao entrar na cena (definido pelo builder da fase).</summary>
        [TextArea] [SerializeField] private string levelTitle = "";

        public static HUD Instance { get; private set; }

        private PlayerAnxiety anxiety;
        private LanternController lantern;
        private float messageTimer, titleTimer = 3.5f;
        private float fadeAlpha = 1f, fadeTarget;

        public void SetTitle(string t) => levelTitle = t;

        private void Awake() => Instance = this;

        private void Start()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                anxiety = p.GetComponent<PlayerAnxiety>();
                lantern = p.GetComponentInChildren<LanternController>();
            }
            GameEvents.Message += ShowMessage;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.BreakdownStarted += OnBreakdown;
                GameManager.Instance.RespawnRequested += OnRespawn;
                GameManager.Instance.TransitionStarted += OnTransition;
            }
            if (messagePanel != null) messagePanel.SetActive(false);
            if (titleText != null) titleText.text = levelTitle;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            GameEvents.Message -= ShowMessage;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.BreakdownStarted -= OnBreakdown;
                GameManager.Instance.RespawnRequested -= OnRespawn;
                GameManager.Instance.TransitionStarted -= OnTransition;
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float k = 1f - Mathf.Exp(-10f * dt);

            if (anxiety != null && anxietyFill != null) anxietyFill.fillAmount = Mathf.Lerp(anxietyFill.fillAmount, anxiety.Normalized, k);
            if (lantern != null && energyFill != null)
            {
                energyFill.fillAmount = Mathf.Lerp(energyFill.fillAmount, lantern.EnergyNormalized, k);
                LanternColorDefinition def = lantern.CurrentColorDef;
                if (def != null)
                {
                    energyFill.color = def.lightColor;
                    if (colorSwatch != null) colorSwatch.color = def.lightColor;
                    if (colorText != null) colorText.text = $"Lanterna {def.displayName}{(lantern.IsOn ? "" : " (apagada)")}";
                }
            }
            if (fragmentsText != null) fragmentsText.text = $"Fragmentos {GameProgress.FragmentCount}/{GameFlow.TotalFragments}";

            if (vignette != null && anxiety != null)
            {
                Color c = vignette.color;
                c.a = Mathf.Lerp(c.a, Mathf.SmoothStep(0f, 0.85f, anxiety.Normalized), k);
                vignette.color = c;
            }

            fadeAlpha = Mathf.MoveTowards(fadeAlpha, fadeTarget, dt * 1.2f);
            if (fade != null) { fade.color = new Color(0f, 0f, 0f, fadeAlpha); fade.raycastTarget = fadeAlpha > 0.5f; }

            if (messageTimer > 0f)
            {
                messageTimer -= dt;
                if (messageTimer <= 0f && messagePanel != null) messagePanel.SetActive(false);
            }
            if (titleText != null && titleTimer > 0f)
            {
                titleTimer -= dt;
                Color c = titleText.color;
                c.a = Mathf.Clamp01(titleTimer);
                titleText.color = c;
            }

            if (pausePanel != null)
                pausePanel.SetActive(GameManager.Instance != null && GameManager.Instance.State == GameState.Paused);
        }

        public void ShowMessage(string text)
        {
            if (messageText == null) return;
            messageText.text = text;
            messageTimer = messageSeconds;
            if (messagePanel != null) messagePanel.SetActive(true);
        }

        /// <summary>Escurece (1) ou clareia (0) a tela.</summary>
        public void FadeTo(float alpha) => fadeTarget = Mathf.Clamp01(alpha);

        private void OnBreakdown() { fadeTarget = 1f; ShowMessage("É demais... preciso respirar."); }
        private void OnRespawn(Vector3 _) => fadeTarget = 0f;
        private void OnTransition() => fadeTarget = 1f;

        // Botões do menu de pausa.
        public void OnContinue() => GameManager.Instance?.TogglePause();

        public void OnMenu()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.SetState(GameState.Playing);
            if (Application.CanStreamedLevelBeLoaded(GameFlow.Menu)) GameManager.Instance.TransitionTo(GameFlow.Menu, 0.3f);
        }
    }
}
