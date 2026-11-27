using Chromophobia.Core;
using Chromophobia.Lantern;
using Chromophobia.Player;
using UnityEngine;

namespace Chromophobia.Items
{
    /// <summary>Desbloqueia uma lanterna colorida (Amarela / Azul) e já a equipa.</summary>
    public class LanternPickup : Pickup
    {
        [SerializeField] private PaintColor color = PaintColor.Yellow;
        [TextArea] [SerializeField] private string message = "";

        public void Configure(PaintColor c, string text)
        {
            color = c;
            message = text;
        }

        protected override bool TryCollect(PlayerController player)
        {
            GameProgress.Unlock(color);
            var lantern = player.GetComponentInChildren<LanternController>();
            if (lantern != null)
            {
                lantern.SelectColor(color);
                lantern.SetPower(true);
            }
            GameEvents.ShowMessage(string.IsNullOrEmpty(message) ? $"Lanterna {color.ToPortuguese()} encontrada!" : message);
            return true;
        }
    }
}
