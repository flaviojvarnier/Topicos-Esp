using Chromophobia.Core;
using Chromophobia.Player;

namespace Chromophobia.Items
{
    /// <summary>Vela: acende na hora e aumenta o raio da luz temporariamente.</summary>
    public class CandlePickup : Pickup
    {
        protected override bool TryCollect(PlayerController player)
        {
            var effect = player.GetComponent<CandleEffect>();
            if (effect == null) return false;
            effect.Light();
            GameEvents.ShowMessage("Uma vela. A luz alcança mais longe por um tempo.");
            return true;
        }
    }
}
