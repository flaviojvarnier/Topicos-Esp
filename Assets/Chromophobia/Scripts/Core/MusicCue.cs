using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Diz ao MusicPlayer qual faixa tocar nesta cena (0 = abafada, 1 = piano).</summary>
    public class MusicCue : MonoBehaviour
    {
        [Range(0, 1)] [SerializeField] private int track;

        public void Configure(int t) => track = t;

        private void Start() => MusicPlayer.Play(track);
    }
}
