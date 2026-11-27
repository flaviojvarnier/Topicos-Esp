using Chromophobia.Core;
using UnityEngine;

namespace Chromophobia.Lantern
{
    /// <summary>Um filtro da lanterna (Branca, Amarela, Azul). Assets > Create > Chromophobia > Lantern Color.</summary>
    [CreateAssetMenu(fileName = "LanternColor", menuName = "Chromophobia/Lantern Color")]
    public class LanternColorDefinition : ScriptableObject
    {
        public PaintColor paintColor = PaintColor.White;
        public string displayName = "Branca";
        public Color lightColor = new Color(1f, 0.95f, 0.85f);
    }
}
