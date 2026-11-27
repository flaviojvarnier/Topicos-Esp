using System.Collections;
using Chromophobia.Core;
using Chromophobia.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Paint
{
    /// <summary>
    /// Fase final: o mundo se colore conforme o Emitê caminha até as pessoas
    /// (cor global e luz ambiente seguem o progresso em X). Ao chegar, elas falam e o jogo termina.
    /// </summary>
    public class FinalColorizer : MonoBehaviour
    {
        [SerializeField] private float startX = 2f;
        [SerializeField] private float endX = 24f;
        [SerializeField] private Light2D globalLight;
        [SerializeField] private float ambientStart = 0.12f;
        [SerializeField] private float ambientEnd = 0.95f;
        [Tooltip("Balões das pessoas, mostrados ao chegar.")]
        [SerializeField] private GameObject[] bubbles;
        [SerializeField] private float endDelay = 5f;
        [SerializeField] private string[] lines =
        {
            "As cores sempre estiveram aqui.",
            "Eram só pessoas. Pessoas que se importam."
        };

        public float Progress { get; private set; }

        private Transform player;
        private bool finished;
        private Color startAmbientColor;
        private int lineIndex;

        public void Configure(float x0, float x1, Light2D global, GameObject[] personBubbles)
        {
            startX = x0;
            endX = x1;
            globalLight = global;
            bubbles = personBubbles;
        }

        private void Start()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            if (globalLight != null) startAmbientColor = globalLight.color;
            foreach (GameObject b in bubbles) if (b != null) b.SetActive(false);
        }

        private void Update()
        {
            if (player == null) return;
            float target = Mathf.Clamp01(Mathf.InverseLerp(startX, endX, player.position.x));
            Progress = Mathf.Max(Progress, Mathf.MoveTowards(Progress, target, Time.deltaTime * 0.5f)); // só aumenta, suave
            float k = Mathf.SmoothStep(0f, 1f, Progress);

            if (ColorMaskManager.Instance != null) ColorMaskManager.Instance.GlobalColor = k;
            if (globalLight != null)
            {
                globalLight.intensity = Mathf.Lerp(ambientStart, ambientEnd, k);
                globalLight.color = Color.Lerp(startAmbientColor, Color.white, k);
            }

            if (lineIndex < lines.Length && Progress >= (lineIndex + 1f) / (lines.Length + 1f))
                GameEvents.ShowMessage(lines[lineIndex++]);

            if (!finished && Progress >= 0.999f) StartCoroutine(Finish());
        }

        private IEnumerator Finish()
        {
            finished = true;
            foreach (GameObject b in bubbles) if (b != null) b.SetActive(true);
            var controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.InputEnabled = false;
            yield return new WaitForSeconds(endDelay);
            GameManager.Instance?.TransitionTo(GameFlow.End, 2f);
        }
    }
}
