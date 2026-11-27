using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Faixas placeholder geradas por código (troque por músicas reais no MusicPlayer).</summary>
    public static class ProceduralMusic
    {
        private const int Rate = 44100;

        /// <summary>Faixa grave e abafada: drone baixo com batimento lento e ruído filtrado (loop de 16 s).</summary>
        public static AudioClip MuffledDrone(float seconds = 16f)
        {
            int n = Mathf.RoundToInt(seconds * Rate);
            var d = new float[n];
            var rng = new System.Random(3);
            float noise = 0f, lp = 0f;
            float[] f = { 55f, 82.5f, 110f };     // ciclos inteiros no loop: sem estalo
            float[] amp = { 0.35f, 0.16f, 0.08f };
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate;
                float s = 0f;
                for (int k = 0; k < f.Length; k++)
                    s += amp[k] * (1f + 0.35f * Mathf.Sin(2f * Mathf.PI * t * (k + 1) / seconds)) * Mathf.Sin(2f * Mathf.PI * f[k] * t);
                noise = noise * 0.996f + ((float)rng.NextDouble() * 2f - 1f) * 0.004f;
                s += noise * 2.5f;
                // "Batida" abafada a cada 2 s.
                float beat = t % 2f;
                s += 0.45f * Mathf.Sin(2f * Mathf.PI * 48f * beat) * Mathf.Exp(-beat * 9f);
                lp += (s - lp) * 0.08f; // passa-baixa simples = som abafado
                d[i] = lp * 0.7f;
            }
            AudioClip clip = AudioClip.Create("Music_Muffled", n, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        /// <summary>Piano suave: arpejos pentatônicos lentos (loop de 16 s).</summary>
        public static AudioClip SoftPiano(float seconds = 16f)
        {
            int n = Mathf.RoundToInt(seconds * Rate);
            var d = new float[n];
            // Dó maior pentatônico, 4 acordes de 4 s (C, Am, F, G) em arpejo.
            float[][] chords =
            {
                new[] { 261.63f, 329.63f, 392.00f, 523.25f },
                new[] { 220.00f, 261.63f, 329.63f, 440.00f },
                new[] { 174.61f, 261.63f, 349.23f, 440.00f },
                new[] { 196.00f, 293.66f, 392.00f, 493.88f },
            };
            const float noteStep = 0.5f;
            for (int c = 0; c < 4; c++)
            for (int j = 0; j < 8; j++)
            {
                float start = c * 4f + j * noteStep;
                float freq = chords[c][j % 4] * (j >= 4 ? 1f : 1f);
                AddNote(d, start, freq, j == 0 ? 0.32f : 0.2f, seconds);
                if (j == 0) AddNote(d, start, chords[c][0] * 0.5f, 0.22f, seconds); // baixo
            }
            AudioClip clip = AudioClip.Create("Music_Piano", n, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        private static void AddNote(float[] d, float start, float freq, float vol, float loop)
        {
            int s0 = Mathf.RoundToInt(start * Rate);
            int len = Mathf.RoundToInt(3f * Rate);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / Rate;
                float env = Mathf.Clamp01(t / 0.008f) * Mathf.Exp(-t * 1.4f);
                float s = Mathf.Sin(2f * Mathf.PI * freq * t)
                          + 0.4f * Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * Mathf.Exp(-t * 2.5f)
                          + 0.15f * Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * Mathf.Exp(-t * 4f);
                int idx = (s0 + i) % d.Length; // a cauda "dá a volta": loop contínuo
                d[idx] += s * env * vol * 0.5f;
            }
        }
    }
}
