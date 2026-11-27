using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Paint
{
    /// <summary>Clarão de luz colorida que cresce e some (feedback quando uma área ganha cor).</summary>
    public class ColorBurst : MonoBehaviour
    {
        private Light2D light2D;
        private float duration, peak, t;

        public static void Spawn(Vector2 position, Color color, float radius, float peakIntensity = 2f, float seconds = 1.4f)
        {
            var go = new GameObject("ColorBurst");
            go.transform.position = position;
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.pointLightOuterRadius = radius;
            l.pointLightInnerRadius = radius * 0.2f;
            l.color = color;
            l.intensity = 0f;
            var b = go.AddComponent<ColorBurst>();
            b.light2D = l;
            b.duration = seconds;
            b.peak = peakIntensity;
        }

        private void Update()
        {
            t += Time.deltaTime;
            float k = t / duration;
            // Sobe rápido, desce devagar.
            light2D.intensity = peak * (k < 0.2f ? k / 0.2f : 1f - (k - 0.2f) / 0.8f);
            if (k >= 1f) Destroy(gameObject);
        }
    }
}
