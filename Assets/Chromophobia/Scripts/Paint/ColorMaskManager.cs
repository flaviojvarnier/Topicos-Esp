using System.Collections.Generic;
using UnityEngine;

namespace Chromophobia.Paint
{
    /// <summary>
    /// Máscara de cor do mundo: textura R8 de baixa resolução cobrindo a fase (0 = cinza, 1 = colorido).
    /// O shader Chromophobia/Sprite-Lit-Desaturate lê essa textura (propriedades globais), então todo
    /// sprite/tilemap com esse material reage. PaintZones pintam círculos nela; a fase final sobe
    /// <see cref="GlobalColor"/>. Uma por cena.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class ColorMaskManager : MonoBehaviour
    {
        private static readonly int MaskTexId = Shader.PropertyToID("_ChromoMaskTex");
        private static readonly int MaskRectId = Shader.PropertyToID("_ChromoMaskRect");
        private static readonly int GlobalColorId = Shader.PropertyToID("_ChromoGlobalColor");
        private static readonly int GreyTintId = Shader.PropertyToID("_ChromoGreyTint");

        public static ColorMaskManager Instance { get; private set; }

        [Tooltip("World area covered by the mask (x, y = bottom-left corner).")]
        [SerializeField] private Rect worldBounds = new Rect(-20, -15, 40, 30);
        [Tooltip("Mask resolution. 4 texels per unit is plenty for soft paint edges.")]
        [Range(1, 16)] [SerializeField] private int texelsPerUnit = 4;
        [Tooltip("Tint of the grey world (cold, slightly blue).")]
        [SerializeField] private Color greyTint = new Color(0.88f, 0.9f, 1f, 1f);
        [Tooltip("Extra saturation applied everywhere (0..1). The last level animates this to 1.")]
        [Range(0f, 1f)] [SerializeField] private float globalColor;

        private Texture2D texture;
        private byte[] data;
        private int width, height;
        private bool dirty;

        private float cachedRestored;
        private float restoredTimer;

        public Rect WorldBounds => worldBounds;

        public float GlobalColor
        {
            get => globalColor;
            set
            {
                globalColor = Mathf.Clamp01(value);
                Shader.SetGlobalFloat(GlobalColorId, globalColor);
            }
        }

        /// <summary>
        /// 0..1: how much of the level's paintable area has been restored (area-weighted
        /// over all PaintZones), blended with GlobalColor. Drives the dynamic music.
        /// </summary>
        public float RestoredFraction => Mathf.Max(cachedRestored, globalColor);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[ColorMask] Two ColorMaskManagers in the scene; disabling the extra one.", this);
                enabled = false;
                return;
            }
            Instance = this;

            width = Mathf.Max(1, Mathf.CeilToInt(worldBounds.width * texelsPerUnit));
            height = Mathf.Max(1, Mathf.CeilToInt(worldBounds.height * texelsPerUnit));
            data = new byte[width * height];
            texture = new Texture2D(width, height, TextureFormat.R8, false, true)
            {
                name = "ChromoColorMask",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            Upload();
        }

        private void OnEnable()
        {
            if (texture == null) return;
            Shader.SetGlobalTexture(MaskTexId, texture);
            Shader.SetGlobalVector(MaskRectId,
                new Vector4(worldBounds.xMin, worldBounds.yMin, 1f / worldBounds.width, 1f / worldBounds.height));
            Shader.SetGlobalFloat(GlobalColorId, globalColor);
            Shader.SetGlobalColor(GreyTintId, greyTint);
        }

        private void OnDisable()
        {
            // z = 0 tells the shader there is no mask (everything grey except GlobalColor).
            Shader.SetGlobalVector(MaskRectId, Vector4.zero);
            Shader.SetGlobalFloat(GlobalColorId, 0f);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (texture != null) Destroy(texture);
        }

        private void LateUpdate()
        {
            if (dirty) Upload();

            restoredTimer -= Time.unscaledDeltaTime;
            if (restoredTimer <= 0f)
            {
                restoredTimer = 0.5f;
                cachedRestored = ComputeRestored();
            }
        }

        private void Upload()
        {
            texture.LoadRawTextureData(data);
            texture.Apply(false);
            dirty = false;
        }

        // --- Painting API -----------------------------------------------------------------

        /// <summary>Adds color in a soft circle, clipped to <paramref name="clip"/> (world rect).</summary>
        public void PaintCircle(Vector2 center, float radius, Rect clip, float amount01)
        {
            if (amount01 <= 0f || radius <= 0f) return;
            RectInt area = ToTexels(Rect.MinMaxRect(center.x - radius, center.y - radius, center.x + radius, center.y + radius));
            RectInt clipT = ToTexels(clip);
            area = Intersect(area, clipT);
            if (area.width <= 0 || area.height <= 0) return;

            float r2 = radius * radius;
            float add = amount01 * 255f;
            for (int y = area.yMin; y < area.yMax; y++)
            for (int x = area.xMin; x < area.xMax; x++)
            {
                Vector2 w = TexelToWorld(x, y);
                float d2 = (w - center).sqrMagnitude;
                if (d2 > r2) continue;
                float falloff = 1f - Mathf.Sqrt(d2) / radius;   // soft brush
                int i = y * width + x;
                data[i] = (byte)Mathf.Min(255, data[i] + Mathf.CeilToInt(add * falloff));
            }
            dirty = true;
        }

        /// <summary>Sets a whole world rect to a value (255 = full color).</summary>
        public void FillRect(Rect rect, byte value = 255)
        {
            RectInt a = ToTexels(rect);
            for (int y = a.yMin; y < a.yMax; y++)
            for (int x = a.xMin; x < a.xMax; x++)
                data[y * width + x] = (byte)Mathf.Max(data[y * width + x], value);
            dirty = true;
        }

        /// <summary>Fraction (0..1) of texels in the rect above <paramref name="threshold"/>.</summary>
        public float Coverage(Rect rect, byte threshold = 160)
        {
            RectInt a = ToTexels(rect);
            int total = a.width * a.height;
            if (total <= 0) return 0f;
            int painted = 0;
            for (int y = a.yMin; y < a.yMax; y++)
            for (int x = a.xMin; x < a.xMax; x++)
                if (data[y * width + x] >= threshold) painted++;
            return (float)painted / total;
        }

        /// <summary>Paints everything (used by the final level / debug).</summary>
        public void FillAll()
        {
            for (int i = 0; i < data.Length; i++) data[i] = 255;
            dirty = true;
        }

        // --- Helpers ----------------------------------------------------------------------

        private float ComputeRestored()
        {
            List<PaintZone> zones = PaintZone.All;
            float area = 0f, painted = 0f;
            foreach (PaintZone z in zones)
            {
                float a = z.WorldRect.width * z.WorldRect.height;
                area += a;
                painted += a * z.Progress;
            }
            return area > 0f ? painted / area : 0f;
        }

        private RectInt ToTexels(Rect world)
        {
            int x0 = Mathf.FloorToInt((world.xMin - worldBounds.xMin) * texelsPerUnit);
            int y0 = Mathf.FloorToInt((world.yMin - worldBounds.yMin) * texelsPerUnit);
            int x1 = Mathf.CeilToInt((world.xMax - worldBounds.xMin) * texelsPerUnit);
            int y1 = Mathf.CeilToInt((world.yMax - worldBounds.yMin) * texelsPerUnit);
            x0 = Mathf.Clamp(x0, 0, width); x1 = Mathf.Clamp(x1, 0, width);
            y0 = Mathf.Clamp(y0, 0, height); y1 = Mathf.Clamp(y1, 0, height);
            return new RectInt(x0, y0, x1 - x0, y1 - y0);
        }

        private Vector2 TexelToWorld(int x, int y) => new Vector2(
            worldBounds.xMin + (x + 0.5f) / texelsPerUnit,
            worldBounds.yMin + (y + 0.5f) / texelsPerUnit);

        private static RectInt Intersect(RectInt a, RectInt b)
        {
            int x0 = Mathf.Max(a.xMin, b.xMin), y0 = Mathf.Max(a.yMin, b.yMin);
            int x1 = Mathf.Min(a.xMax, b.xMax), y1 = Mathf.Min(a.yMax, b.yMax);
            return new RectInt(x0, y0, Mathf.Max(0, x1 - x0), Mathf.Max(0, y1 - y0));
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.4f, 1f, 0.6f, 0.6f);
            Gizmos.DrawWireCube(worldBounds.center, worldBounds.size);
        }
    }
}
