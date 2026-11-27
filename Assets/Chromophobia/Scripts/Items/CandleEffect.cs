using Chromophobia.Lantern;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Items
{
    /// <summary>Vela acesa: aumenta o raio da luz por alguns segundos (só altera o raio do Light2D).</summary>
    public class CandleEffect : MonoBehaviour
    {
        [SerializeField] private float duration = 15f;
        [SerializeField] private float radiusMultiplier = 1.6f;
        [Tooltip("Luz quente extra em volta do Emitê enquanto a vela queima.")]
        [SerializeField] private Light2D candleLight;

        public bool IsBurning => timer > 0f;
        public float Remaining => duration > 0f ? timer / duration : 0f;

        private float timer;
        private LanternController lantern;

        private void Awake()
        {
            lantern = GetComponentInChildren<LanternController>();
            if (candleLight != null) candleLight.enabled = false;
        }

        public void Light()
        {
            timer = duration;
            if (candleLight != null) candleLight.enabled = true;
        }

        private void Update()
        {
            if (timer <= 0f) return;
            timer -= Time.deltaTime;
            bool on = timer > 0f;
            if (lantern != null) lantern.RadiusMultiplier = on ? radiusMultiplier : 1f;
            if (candleLight != null)
            {
                candleLight.enabled = on;
                candleLight.intensity = 0.8f + 0.15f * Mathf.PerlinNoise(Time.time * 6f, 0.5f);
            }
        }
    }
}
