using System;
using System.Collections.Generic;
using Chromophobia.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Lantern
{
    /// <summary>
    /// Lanterna do Emitê: cone Light2D girado pelo AimPivot do jogador.
    /// Clique esquerdo liga/desliga; segurar o direito = facho concentrado.
    /// Gasta energia; pisca com pouca energia; apaga quando acaba.
    /// O cone aponta para o +Y local (convenção do Light2D).
    /// </summary>
    public class LanternController : MonoBehaviour
    {
        /// <summary>Lanternas ativas (inimigos e zonas de tinta consultam).</summary>
        public static readonly List<LanternController> Active = new List<LanternController>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active.Clear();

        [SerializeField] private LanternSettings settings;
        [SerializeField] private InputReader input;
        [SerializeField] private Light2D beam;

        public bool IsOn { get; private set; }
        public float Energy { get; private set; }
        public float EnergyNormalized => Energy / settings.maxEnergy;
        public bool IsEmpty => Energy <= 0f;
        /// <summary>0 = facho aberto, 1 = concentrado (transição suave).</summary>
        public float FocusBlend { get; private set; }
        public bool IsFocused => FocusBlend > 0.7f;
        /// <summary>Multiplicador temporário do raio (velas).</summary>
        public float RadiusMultiplier { get; set; } = 1f;
        public BeamProfile Current { get; private set; }
        public Color LightColor { get; set; }
        public LanternSettings Settings => settings;

        public Vector2 Origin => transform.position;
        public Vector2 Direction => transform.up;

        public event Action<float> EnergyChanged;

        private float power; // 0 apagada, 1 acesa (fade)

        private void Awake()
        {
            Energy = settings.maxEnergy * settings.startEnergy;
            IsOn = Energy > 0f;
            power = IsOn ? 1f : 0f;
            Current = settings.wide;
            LightColor = settings.whiteLight;
            beam.lightType = Light2D.LightType.Point;
            beam.shadowsEnabled = settings.castShadows;
            beam.shadowIntensity = settings.shadowIntensity;
            Apply(power);
        }

        private void OnEnable()
        {
            Active.Add(this);
            if (input == null) return;
            input.Enable();
            input.ToggleLanternPressed += TogglePower;
        }

        private void OnDisable()
        {
            Active.Remove(this);
            if (input == null) return;
            input.ToggleLanternPressed -= TogglePower;
            input.Disable();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            bool wantFocus = IsOn && input != null && input.FocusHeld &&
                             (GameManager.Instance == null || GameManager.Instance.IsPlaying);
            float k = 1f - Mathf.Exp(-settings.transitionSpeed * dt);
            FocusBlend = Mathf.Lerp(FocusBlend, wantFocus ? 1f : 0f, k);
            power = Mathf.Lerp(power, IsOn ? 1f : 0f, k);

            BeamProfile p = BeamProfile.Lerp(settings.wide, settings.focused, FocusBlend);
            p.outerRadius *= RadiusMultiplier;
            p.innerRadius *= RadiusMultiplier;
            Current = p;

            if (IsOn) Spend(p.drainPerSecond * dt);
            Apply(power * Flicker());
        }

        public void TogglePower()
        {
            if (Time.timeScale <= 0f) return;
            SetPower(!IsOn);
        }

        public void SetPower(bool on)
        {
            if (on && IsEmpty) on = false;
            IsOn = on;
        }

        /// <summary>Gasta energia (também usada pela tinta). Retorna falso se não havia energia.</summary>
        public bool Spend(float amount)
        {
            if (Energy <= 0f) return false;
            Energy = Mathf.Max(0f, Energy - amount);
            EnergyChanged?.Invoke(EnergyNormalized);
            if (IsEmpty) SetPower(false);
            return true;
        }

        /// <summary>Recarga (frascos de pigmento / óleo).</summary>
        public void AddEnergy(float amount)
        {
            Energy = Mathf.Clamp(Energy + amount, 0f, settings.maxEnergy);
            EnergyChanged?.Invoke(EnergyNormalized);
        }

        /// <summary>O ponto está dentro do cone (raio + ângulo + sem parede no meio)? Força 0..1.</summary>
        public bool IsPointLit(Vector2 point, out float strength)
        {
            strength = 0f;
            if (!IsOn || power < 0.5f) return false;
            Vector2 to = point - Origin;
            float dist = to.magnitude;
            BeamProfile p = Current;
            if (dist > p.outerRadius) return false;
            float angle = dist > 0.001f ? Vector2.Angle(Direction, to) : 0f;
            if (angle > p.outerAngle * 0.5f) return false;
            if (settings.blockers.value != 0 && Physics2D.Linecast(Origin, point, settings.blockers)) return false;

            float radial = 1f - Mathf.InverseLerp(p.innerRadius, p.outerRadius, dist);
            float angular = 1f - Mathf.InverseLerp(p.innerAngle * 0.5f, p.outerAngle * 0.5f, angle);
            strength = Mathf.Clamp01(radial) * Mathf.Clamp01(angular);
            return true;
        }

        public bool IsPointInFocusedBeam(Vector2 point) => IsFocused && IsPointLit(point, out _);

        private float Flicker()
        {
            if (!IsOn || EnergyNormalized > settings.lowEnergy) return 1f;
            float severity = 1f - EnergyNormalized / Mathf.Max(0.0001f, settings.lowEnergy);
            return 1f - settings.flickerStrength * severity * Mathf.PerlinNoise(Time.time * settings.flickerSpeed, 0.37f);
        }

        private void Apply(float brightness)
        {
            BeamProfile p = Current;
            beam.pointLightOuterRadius = p.outerRadius;
            beam.pointLightInnerRadius = Mathf.Min(p.innerRadius, p.outerRadius);
            beam.pointLightOuterAngle = p.outerAngle;
            beam.pointLightInnerAngle = Mathf.Min(p.innerAngle, p.outerAngle);
            beam.falloffIntensity = p.falloff;
            beam.color = LightColor;
            beam.intensity = p.intensity * brightness;
            beam.enabled = brightness > 0.01f;
        }
    }
}
