using Chromophobia.Core;
using Chromophobia.Lantern;
using Chromophobia.Player;
using UnityEngine;

namespace Chromophobia.Items
{
    /// <summary>Frasco de pigmento ou óleo: recarrega a energia única da lanterna. Fica no chão se ela estiver cheia.</summary>
    public class EnergyPickup : Pickup
    {
        [SerializeField] private string label = "Frasco de pigmento";
        [SerializeField] private float amount = 35f;

        public void Configure(string text, float value)
        {
            label = text;
            amount = value;
        }

        protected override bool TryCollect(PlayerController player)
        {
            var lantern = player.GetComponentInChildren<LanternController>();
            if (lantern == null || lantern.EnergyNormalized >= 0.999f) return false;
            lantern.AddEnergy(amount);
            GameEvents.ShowMessage($"{label}: +energia.");
            return true;
        }
    }
}
