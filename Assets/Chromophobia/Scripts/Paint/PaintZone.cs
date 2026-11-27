using System;
using System.Collections.Generic;
using Chromophobia.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Chromophobia.Paint
{
    /// <summary>
    /// Área retangular que passa de cinza a colorida quando a luz da cor certa a atinge
    /// (mistura exata: Verde exige os fachos Amarelo E Azul). A luz "pinta" círculos suaves;
    /// ao passar do limite de cobertura a zona inteira se colore e dispara <see cref="onRestored"/>.
    /// Pintar gasta a energia da lanterna.
    /// </summary>
    public class PaintZone : MonoBehaviour
    {
        public static readonly List<PaintZone> All = new List<PaintZone>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => All.Clear();

        [Tooltip("Size of the zone in world units, centered on this transform.")]
        [SerializeField] private Vector2 size = new Vector2(6f, 4f);
        [SerializeField] private PaintColor requiredColor = PaintColor.Yellow;

        [Header("Painting")]
        [Tooltip("Distance between sample points inside the zone.")]
        [Min(0.25f)] [SerializeField] private float sampleSpacing = 0.75f;
        [Tooltip("Radius of each paint 'splash' at a lit sample point.")]
        [Min(0.1f)] [SerializeField] private float brushRadius = 1.1f;
        [Tooltip("How fast color builds up (mask amount per second at full light).")]
        [Min(0f)] [SerializeField] private float paintSpeed = 1.6f;
        [Tooltip("Paint (tinta) consumed per second while this zone is being painted.")]
        [Min(0f)] [SerializeField] private float paintCostPerSecond = 3f;
        [Tooltip("Coverage (0..1) at which the zone completes and fills entirely.")]
        [Range(0.1f, 1f)] [SerializeField] private float completeThreshold = 0.8f;

        [Header("Events")]
        public UnityEvent onRestored;

        public event Action<PaintZone> Restored;

        public PaintColor RequiredColor => requiredColor;
        public bool IsRestored { get; private set; }
        /// <summary>0..1 (1 when restored).</summary>
        public float Progress { get; private set; }
        public Rect WorldRect => new Rect((Vector2)transform.position - size * 0.5f, size);

        private readonly List<Vector2> samples = new List<Vector2>();
        private readonly List<ILightSource> contributors = new List<ILightSource>();
        private readonly HashSet<ILightSource> payingThisTick = new HashSet<ILightSource>();
        private float tickTimer, coverageTimer;
        private const float TickInterval = 0.1f;

        public void Configure(Vector2 newSize, PaintColor color)
        {
            size = newSize;
            requiredColor = color;
        }

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private void Start() => BuildSamples();

        private void BuildSamples()
        {
            samples.Clear();
            Rect r = WorldRect;
            int nx = Mathf.Max(1, Mathf.RoundToInt(r.width / sampleSpacing));
            int ny = Mathf.Max(1, Mathf.RoundToInt(r.height / sampleSpacing));
            for (int y = 0; y < ny; y++)
            for (int x = 0; x < nx; x++)
                samples.Add(new Vector2(r.xMin + (x + 0.5f) * r.width / nx, r.yMin + (y + 0.5f) * r.height / ny));
        }

        private void Update()
        {
            if (IsRestored || ColorMaskManager.Instance == null || requiredColor == PaintColor.White) return;

            tickTimer += Time.deltaTime;
            if (tickTimer < TickInterval) return;
            float dt = tickTimer;
            tickTimer = 0f;

            PaintTick(dt);

            coverageTimer -= dt;
            if (coverageTimer <= 0f)
            {
                coverageTimer = 0.3f;
                Progress = Mathf.Clamp01(ColorMaskManager.Instance.Coverage(WorldRect) / completeThreshold);
                if (Progress >= 1f) Restore();
            }
        }

        private void PaintTick(float dt)
        {
            // Cheap reject: is any colored light near the zone at all?
            Rect r = WorldRect;
            bool anyColored = false;
            foreach (ILightSource s in LightSources.All)
                if (s.Color != PaintColor.White && s.CanPaint) { anyColored = true; break; }
            if (!anyColored) return;

            ColorMaskManager mask = ColorMaskManager.Instance;
            payingThisTick.Clear();

            foreach (Vector2 p in samples)
            {
                PaintColor mix = LightSources.ColorAt(p, out bool lit, out float strength, contributors);
                if (!lit || mix != requiredColor) continue;

                bool allCanPaint = true;
                foreach (ILightSource c in contributors) allCanPaint &= c.CanPaint;
                if (!allCanPaint) continue;

                mask.PaintCircle(p, brushRadius, r, paintSpeed * dt * Mathf.Lerp(0.35f, 1f, strength));
                foreach (ILightSource c in contributors) payingThisTick.Add(c);
            }

            foreach (ILightSource c in payingThisTick) c.ConsumePaint(paintCostPerSecond * dt);
        }

        /// <summary>Instantly restores the zone (also used by scripted events).</summary>
        public void Restore()
        {
            if (IsRestored) return;
            IsRestored = true;
            Progress = 1f;
            ColorMaskManager.Instance?.FillRect(WorldRect);
            ColorBurst.Spawn(transform.position, requiredColor.ToColor(), Mathf.Max(size.x, size.y) * 0.8f);
            Restored?.Invoke(this);
            onRestored?.Invoke();
        }

        private void OnDrawGizmos()
        {
            Color c = requiredColor.ToColor();
            c.a = IsRestored ? 0.15f : 0.5f;
            Gizmos.color = c;
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
