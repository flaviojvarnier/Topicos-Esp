using Chromophobia.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chromophobia.UI
{
    /// <summary>Tela final: texto de encerramento, fragmentos encontrados e botões.</summary>
    public class EndScreen : MonoBehaviour
    {
        [SerializeField] private Text statsText;
        [SerializeField] private CanvasGroup group;

        private void Start()
        {
            Time.timeScale = 1f;
            if (statsText != null)
                statsText.text = $"Fragmentos de Memória: {GameProgress.FragmentCount}/{GameFlow.TotalFragments}";
            if (group != null) group.alpha = 0f;
        }

        private void Update()
        {
            if (group != null) group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.deltaTime * 0.4f);
        }

        public void OnMenu()
        {
            string target = Application.CanStreamedLevelBeLoaded(GameFlow.Menu) ? GameFlow.Menu : GameFlow.Level1;
            if (target == GameFlow.Level1) GameProgress.NewGame();
            SceneManager.LoadScene(target);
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
