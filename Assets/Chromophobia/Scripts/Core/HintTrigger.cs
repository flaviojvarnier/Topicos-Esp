using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Área invisível que mostra uma dica uma única vez quando o Emitê entra.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class HintTrigger : MonoBehaviour
    {
        [TextArea] [SerializeField] private string text = "...";
        private bool shown;

        public void Configure(string hint) => text = hint;

        private void Awake() => GetComponent<Collider2D>().isTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (shown || !other.CompareTag("Player")) return;
            shown = true;
            GameEvents.ShowMessage(text);
        }
    }
}
