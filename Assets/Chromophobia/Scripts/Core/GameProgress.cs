using System;
using System.Collections.Generic;
using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>
    /// Progresso da partida atual (sem save em disco: a demo é curta):
    /// lanternas desbloqueadas e Fragmentos de Memória coletados.
    /// </summary>
    public static class GameProgress
    {
        private static PaintColor unlocked;
        private static readonly HashSet<string> fragments = new HashSet<string>();

        public static event Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            unlocked = PaintColor.White;
            fragments.Clear();
            Changed = null;
        }

        public static void NewGame()
        {
            unlocked = PaintColor.White;
            fragments.Clear();
            Changed?.Invoke();
        }

        public static bool IsUnlocked(PaintColor c) => c == PaintColor.White || unlocked.Contains(c);

        public static void Unlock(PaintColor c)
        {
            unlocked |= c;
            Changed?.Invoke();
        }

        public static int FragmentCount => fragments.Count;
        public static bool HasFragment(string id) => fragments.Contains(id);

        public static bool CollectFragment(string id)
        {
            if (string.IsNullOrEmpty(id) || !fragments.Add(id)) return false;
            Changed?.Invoke();
            return true;
        }
    }
}
