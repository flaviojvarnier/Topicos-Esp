using System;
using Chromophobia.Core;
using UnityEngine;

namespace Chromophobia.Player
{
    /// <summary>
    /// Barra de ansiedade. Doutores a enchem (por segundo enquanto algo acontece, ou de uma vez no contato);
    /// ela se acalma sozinha. No máximo: crise e volta ao checkpoint.
    /// </summary>
    public class PlayerAnxiety : MonoBehaviour
    {
        [Min(1f)] [SerializeField] private float max = 100f;
        [Tooltip("Quanto acalma por segundo quando nada estressa.")]
        [Min(0f)] [SerializeField] private float calmPerSecond = 8f;
        [Tooltip("Segundos sem estresse antes de começar a acalmar.")]
        [Min(0f)] [SerializeField] private float calmDelay = 1.2f;

        public float Value { get; private set; }
        public float Normalized => Value / max;
        public bool IsStressed { get; private set; }

        public event Action<float> Changed;

        private float pending;
        private float calmTimer;
        private bool broke;

        /// <summary>Chame todo frame enquanto a fonte estiver ativa.</summary>
        public void AddPerSecond(float rate) { if (rate > 0f) pending += rate; }

        public void AddInstant(float amount)
        {
            if (broke) return;
            Value = Mathf.Clamp(Value + amount, 0f, max);
            if (amount > 0f) calmTimer = calmDelay;
            Changed?.Invoke(Normalized);
            CheckBreakdown();
        }

        public void ResetAnxiety()
        {
            Value = 0f;
            pending = 0f;
            broke = false;
            Changed?.Invoke(Normalized);
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            IsStressed = pending > 0f;
            float before = Value;

            if (IsStressed && !broke) { Value = Mathf.Min(max, Value + pending * dt); calmTimer = calmDelay; }
            else if (calmTimer > 0f) calmTimer -= dt;
            else Value = Mathf.Max(0f, Value - calmPerSecond * dt);

            pending = 0f;
            if (!Mathf.Approximately(before, Value)) Changed?.Invoke(Normalized);
            CheckBreakdown();
        }

        private void CheckBreakdown()
        {
            if (broke || Value < max) return;
            broke = true;
            GameManager.Instance?.Breakdown();
        }
    }
}
