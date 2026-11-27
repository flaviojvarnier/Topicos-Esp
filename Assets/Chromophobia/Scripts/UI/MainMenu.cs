using Chromophobia.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chromophobia.UI
{
    /// <summary>Menu inicial: Jogar / Sair, com fade para preto ao começar.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Image fade;

        private float alpha = 1f, target;
        private bool starting;

        private void Start() => Time.timeScale = 1f;

        private void Update()
        {
            alpha = Mathf.MoveTowards(alpha, target, Time.unscaledDeltaTime * 1.2f);
            if (fade != null) { fade.color = new Color(0f, 0f, 0f, alpha); fade.raycastTarget = alpha > 0.05f; }
            if (starting && alpha >= 1f) SceneManager.LoadScene(GameFlow.Level1);
        }

        public void OnPlay()
        {
            if (starting) return;
            GameProgress.NewGame();
            starting = true;
            target = 1f;
        }

        public void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
