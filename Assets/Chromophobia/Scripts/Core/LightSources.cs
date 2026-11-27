using System.Collections.Generic;
using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Qualquer coisa que emite luz de jogo: a lanterna e o projetor do puzzle.</summary>
    public interface ILightSource
    {
        PaintColor Color { get; }
        /// <summary>O ponto está iluminado (com linha de visão)? Força 0..1.</summary>
        bool IsPointLit(Vector2 point, out float strength);
        /// <summary>Pode pintar agora (colorida e com energia)?</summary>
        bool CanPaint { get; }
        /// <summary>Chamado pelas zonas enquanto esta luz as pinta.</summary>
        void ConsumePaint(float amount);
    }

    /// <summary>Registro das fontes de luz + qual cor chega a um ponto.</summary>
    public static class LightSources
    {
        public static readonly List<ILightSource> All = new List<ILightSource>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => All.Clear();

        public static void Register(ILightSource s) { if (!All.Contains(s)) All.Add(s); }
        public static void Unregister(ILightSource s) => All.Remove(s);

        /// <summary>Mistura (OU) das cores que atingem o ponto. <paramref name="lit"/> = alguma luz chega.</summary>
        public static PaintColor ColorAt(Vector2 point, out bool lit, out float strength, List<ILightSource> colored = null)
        {
            PaintColor mix = PaintColor.White;
            lit = false;
            strength = 0f;
            colored?.Clear();
            foreach (ILightSource s in All)
            {
                if (!s.IsPointLit(point, out float st)) continue;
                lit = true;
                strength = Mathf.Max(strength, st);
                if (s.Color == PaintColor.White) continue;
                mix |= s.Color;
                colored?.Add(s);
            }
            return mix;
        }
    }
}
