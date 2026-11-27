using Chromophobia.Core;
using Chromophobia.Player;
using UnityEngine;

namespace Chromophobia.Items
{
    /// <summary>Fragmento de Memória (foto, carta, desenho): conta um pedaço da história do Emitê.</summary>
    public class MemoryFragment : Pickup
    {
        [SerializeField] private string fragmentId = "F1";
        [SerializeField] private string title = "Uma foto";
        [TextArea] [SerializeField] private string text = "...";

        public void Configure(string id, string newTitle, string newText)
        {
            fragmentId = id;
            title = newTitle;
            text = newText;
        }

        protected override void Update()
        {
            base.Update();
            if (visual != null) visual.Rotate(0f, 0f, 50f * Time.deltaTime);
        }

        protected override bool TryCollect(PlayerController player)
        {
            if (GameProgress.CollectFragment(fragmentId))
                GameEvents.ShowMessage($"<b>{title}</b>  ({GameProgress.FragmentCount}/{GameFlow.TotalFragments})\n{text}");
            return true;
        }
    }
}
