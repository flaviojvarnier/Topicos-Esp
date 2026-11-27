using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Core
{
    /// <summary>Poste de luz: ao encostar, vira o ponto de retorno quando a ansiedade enche.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [Tooltip("Ativo desde o início (ponto inicial da fase).")]
        [SerializeField] private bool activeOnStart;
        [SerializeField] private Light2D lamp;

        public bool IsActive { get; private set; }

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            if (lamp != null) lamp.intensity = 0.15f;
        }

        private void Start()
        {
            if (activeOnStart) Activate(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsActive && other.CompareTag("Player")) Activate(true);
        }

        public void Activate(bool announce)
        {
            if (GameManager.Instance == null) return;
            IsActive = true;
            GameManager.Instance.RegisterCheckpoint(transform.position);
            if (lamp != null) lamp.intensity = 1.1f;
            if (announce) GameEvents.ShowMessage("Um pouco de calma aqui. (checkpoint)");
        }
    }
}
