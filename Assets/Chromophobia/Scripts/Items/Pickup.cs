using Chromophobia.Player;
using UnityEngine;

namespace Chromophobia.Items
{
    /// <summary>Base de tudo que é coletado ao passar por cima (precisa de um Collider2D trigger).</summary>
    [RequireComponent(typeof(Collider2D))]
    public abstract class Pickup : MonoBehaviour
    {
        [Tooltip("Filho que flutua para cima e para baixo.")]
        [SerializeField] protected Transform visual;

        private Vector3 basePos;
        private bool collected;

        protected virtual void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            if (visual != null) basePos = visual.localPosition;
        }

        protected virtual void Update()
        {
            if (visual != null) visual.localPosition = basePos + Vector3.up * Mathf.Sin(Time.time * 2.5f) * 0.08f;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected) return;
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !TryCollect(player)) return;
            collected = true;
            gameObject.SetActive(false);
        }

        /// <summary>Retorne falso para deixar o item no chão (ex.: energia já cheia).</summary>
        protected abstract bool TryCollect(PlayerController player);
    }
}
