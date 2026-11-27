using Chromophobia.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Paint
{
    /// <summary>
    /// Holofote fixo de uma cor (puzzle). Seu cone (+Y local) é uma fonte de luz:
    /// cruze-o com a lanterna para misturar cores (Amarelo + Azul = Verde).
    /// </summary>
    public class LightProjector : MonoBehaviour, ILightSource
    {
        [SerializeField] private PaintColor color = PaintColor.Yellow;
        [SerializeField] private float range = 7f;
        [Range(5f, 180f)] [SerializeField] private float angle = 30f;
        [SerializeField] private Light2D beam;

        public PaintColor Color => color;
        public bool CanPaint => true;
        public void ConsumePaint(float amount) { }

        private int wallMask;

        public void Configure(PaintColor c, float newRange, float newAngle, Light2D light)
        {
            color = c;
            range = newRange;
            angle = newAngle;
            beam = light;
        }

        private void Awake()
        {
            wallMask = LayerMask.GetMask("Wall");
            if (beam != null)
            {
                beam.color = color.ToColor();
                beam.pointLightOuterRadius = range;
                beam.pointLightOuterAngle = angle;
                beam.pointLightInnerAngle = angle * 0.6f;
            }
        }

        private void OnEnable() => LightSources.Register(this);
        private void OnDisable() => LightSources.Unregister(this);

        public bool IsPointLit(Vector2 point, out float strength)
        {
            strength = 0f;
            Vector2 origin = transform.position;
            Vector2 to = point - origin;
            float d = to.magnitude;
            if (d > range || Vector2.Angle(transform.up, to) > angle * 0.5f) return false;
            if (Physics2D.Linecast(origin + (Vector2)transform.up * 0.4f, point, wallMask)) return false;
            strength = Mathf.Clamp01(1f - d / range);
            return true;
        }
    }
}
