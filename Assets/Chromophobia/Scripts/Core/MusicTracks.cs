using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>
    /// As 2 músicas do jogo. Fica em Assets/Chromophobia/Resources/MusicTracks.asset:
    /// arraste suas faixas aqui. Vazio = placeholder gerado por código.
    /// </summary>
    [CreateAssetMenu(fileName = "MusicTracks", menuName = "Chromophobia/Music Tracks")]
    public class MusicTracks : ScriptableObject
    {
        [Tooltip("Faixa 0: abafada/grave (menu e rua).")]
        public AudioClip muffled;
        [Tooltip("Faixa 1: piano suave (apartamento e final).")]
        public AudioClip piano;
        [Range(0f, 1f)] public float volume = 0.6f;
        [Min(0.1f)] public float fadeSeconds = 2.5f;
    }
}
