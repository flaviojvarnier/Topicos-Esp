using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Fim da fase: ao entrar, escurece a tela e carrega a próxima cena.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class LevelExit : MonoBehaviour
    {
        [SerializeField] private string nextScene = GameFlow.Level2;
        private bool used;

        public void Configure(string scene) => nextScene = scene;

        private void Awake() => GetComponent<Collider2D>().isTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (used || !other.CompareTag("Player")) return;
            used = true;
            GameManager.Instance?.TransitionTo(nextScene);
        }
    }
}
