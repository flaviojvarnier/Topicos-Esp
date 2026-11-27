using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>
    /// Toca as 2 faixas do jogo com fade entre elas e sobrevive à troca de cena:
    /// 0 = faixa abafada/grave (rua), 1 = piano suave (apartamento/final).
    /// As faixas vêm de Resources/MusicTracks (arraste as suas lá); vazias = placeholders gerados por código.
    /// Cada cena diz qual faixa quer com um <see cref="MusicCue"/>.
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        public static MusicPlayer Instance { get; private set; }

        private AudioClip[] tracks;
        private float volume = 0.6f;
        private float fadeSeconds = 2.5f;

        private AudioSource a, b;
        private int current = -1;

        /// <summary>Garante um MusicPlayer persistente e toca a faixa pedida.</summary>
        public static void Play(int track)
        {
            if (Instance == null)
            {
                var go = new GameObject("MusicPlayer");
                go.AddComponent<MusicPlayer>();
            }
            Instance.CrossfadeTo(track);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            a = gameObject.AddComponent<AudioSource>();
            b = gameObject.AddComponent<AudioSource>();
            foreach (AudioSource s in new[] { a, b }) { s.loop = true; s.playOnAwake = false; s.volume = 0f; }
            var cfg = Resources.Load<MusicTracks>("MusicTracks");
            tracks = new AudioClip[2];
            if (cfg != null)
            {
                tracks[0] = cfg.muffled;
                tracks[1] = cfg.piano;
                volume = cfg.volume;
                fadeSeconds = cfg.fadeSeconds;
            }
            if (tracks[0] == null) tracks[0] = ProceduralMusic.MuffledDrone();
            if (tracks[1] == null) tracks[1] = ProceduralMusic.SoftPiano();
        }

        public void CrossfadeTo(int track)
        {
            track = Mathf.Clamp(track, 0, tracks.Length - 1);
            if (track == current) return;
            current = track;
            // "b" vira a faixa que entra; "a" a que sai.
            (a, b) = (b, a);
            b.clip = tracks[track];
            b.volume = 0f;
            b.Play();
        }

        private void Update()
        {
            float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeSeconds) * volume;
            b.volume = Mathf.MoveTowards(b.volume, volume, step);
            a.volume = Mathf.MoveTowards(a.volume, 0f, step);
            if (a.volume <= 0f && a.isPlaying) a.Stop();
        }
    }
}
