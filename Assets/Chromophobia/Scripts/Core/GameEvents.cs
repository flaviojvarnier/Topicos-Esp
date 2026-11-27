using System;
using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Avisos globais (jogo → HUD).</summary>
    public static class GameEvents
    {
        /// <summary>Mensagem curta na tela (itens, dicas, falas).</summary>
        public static event Action<string> Message;

        public static void ShowMessage(string text) => Message?.Invoke(text);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Message = null;
    }
}
