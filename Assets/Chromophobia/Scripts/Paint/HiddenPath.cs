using Chromophobia.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Chromophobia.Paint
{
    /// <summary>
    /// Caminho/ponte que só existe no mundo "real": quase invisível até a luz amarela bater nele por um
    /// instante. Ao revelar: aparece, desliga o colisor do buraco e pinta sua área.
    /// </summary>
    public class HiddenPath : MonoBehaviour
    {
        [SerializeField] private Vector2 size = new Vector2(2f, 2f);
        [SerializeField] private PaintColor revealColor = PaintColor.Yellow;
        [Tooltip("Seconds of continuous light needed to reveal.")]
        [Min(0f)] [SerializeField] private float revealTime = 0.6f;
        [Tooltip("Faint alpha while hidden, as a hint.")]
        [Range(0f, 1f)] [SerializeField] private float hiddenAlpha = 0.06f;

        [SerializeField] private SpriteRenderer[] visuals;
        [Tooltip("Colliders removed on reveal (e.g. the pit under the bridge).")]
        [SerializeField] private Collider2D[] disableOnReveal;
        [Tooltip("Colliders added on reveal (e.g. railings).")]
        [SerializeField] private Collider2D[] enableOnReveal;

        public UnityEvent onRevealed;

        public bool IsRevealed { get; private set; }

        private float timer;
        private float alpha;
        private Vector2[] samples;

        public void Configure(Vector2 newSize, SpriteRenderer[] newVisuals, Collider2D[] toDisable, Collider2D[] toEnable)
        {
            size = newSize;
            visuals = newVisuals;
            disableOnReveal = toDisable;
            enableOnReveal = toEnable;
        }

        private void Start()
        {
            Vector2 c = transform.position;
            Vector2 h = size * 0.35f;
            samples = new[] { c, c + new Vector2(h.x, h.y), c + new Vector2(-h.x, h.y), c + new Vector2(h.x, -h.y), c + new Vector2(-h.x, -h.y) };
            alpha = hiddenAlpha;
            ApplyAlpha();
            foreach (Collider2D col in enableOnReveal) if (col) col.enabled = false;
        }

        private void Update()
        {
            if (IsRevealed)
            {
                if (alpha < 1f) { alpha = Mathf.MoveTowards(alpha, 1f, Time.deltaTime * 1.5f); ApplyAlpha(); }
                return;
            }

            bool lit = false;
            foreach (Vector2 p in samples)
            {
                PaintColor mix = LightSources.ColorAt(p, out bool any, out _);
                if (any && mix.Contains(revealColor)) { lit = true; break; }
            }

            timer = lit ? timer + Time.deltaTime : Mathf.Max(0f, timer - Time.deltaTime * 0.5f);
            // Shimmer while being revealed.
            alpha = Mathf.Lerp(hiddenAlpha, 0.6f, revealTime > 0f ? timer / revealTime : 1f);
            ApplyAlpha();

            if (timer >= revealTime) Reveal();
        }

        public void Reveal()
        {
            if (IsRevealed) return;
            IsRevealed = true;
            foreach (Collider2D col in disableOnReveal) if (col) col.enabled = false;
            foreach (Collider2D col in enableOnReveal) if (col) col.enabled = true;
            ColorMaskManager.Instance?.FillRect(new Rect((Vector2)transform.position - size * 0.5f, size));
            ColorBurst.Spawn(transform.position, revealColor.ToColor(), Mathf.Max(size.x, size.y) * 1.5f);
            GameEvents.ShowMessage("Um caminho escondido apareceu.");
            onRevealed?.Invoke();
        }

        private void ApplyAlpha()
        {
            if (visuals == null) return;
            foreach (SpriteRenderer sr in visuals)
            {
                if (!sr) continue;
                Color c = sr.color;
                c.a = alpha;
                sr.color = c;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.5f);
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
