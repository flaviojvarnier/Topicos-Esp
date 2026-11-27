using System;
using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>
    /// Cores de luz/tinta. São flags: cruzar fachos é um OU (Amarelo | Azul = Verde).
    /// Branco (0) só ilumina, nunca pinta.
    /// </summary>
    [Flags]
    public enum PaintColor
    {
        White = 0,
        Yellow = 1,
        Blue = 2,
        Green = Yellow | Blue
    }

    public static class PaintColors
    {
        public static Color ToColor(this PaintColor c) => c switch
        {
            PaintColor.Yellow => new Color(1f, 0.85f, 0.25f),
            PaintColor.Blue => new Color(0.3f, 0.55f, 1f),
            PaintColor.Green => new Color(0.35f, 0.9f, 0.4f),
            _ => new Color(1f, 0.95f, 0.85f)
        };

        public static string ToPortuguese(this PaintColor c) => c switch
        {
            PaintColor.Yellow => "Amarela",
            PaintColor.Blue => "Azul",
            PaintColor.Green => "Verde",
            _ => "Branca"
        };

        public static bool Contains(this PaintColor mix, PaintColor primary) =>
            primary != PaintColor.White && (mix & primary) == primary;
    }
}
