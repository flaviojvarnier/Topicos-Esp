using System.Collections;
using Chromophobia.Core;
using Chromophobia.Items;
using Chromophobia.Lantern;
using Chromophobia.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    public class ItemTests
    {
        private static GameObject player;

        private static IEnumerator Load()
        {
            GameProgress.NewGame();
            SceneManager.LoadScene("Test_Etapa4");
            yield return null;
            player = GameObject.FindGameObjectWithTag("Player");
        }

        private static IEnumerator WalkOnto<T>() where T : Pickup
        {
            var item = Object.FindFirstObjectByType<T>();
            player.GetComponent<PlayerController>().Teleport(item.transform.position);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return null;
        }

        [UnityTest] public IEnumerator Etapa4_Runs() { yield return Load(); yield return new WaitForSeconds(3f); }

        [UnityTest]
        public IEnumerator Candle_IncreasesLightRadius()
        {
            yield return Load();
            var lantern = player.GetComponentInChildren<LanternController>();
            yield return WalkOnto<CandlePickup>();
            yield return null;
            Assert.Greater(lantern.RadiusMultiplier, 1f);
        }

        [UnityTest]
        public IEnumerator Flask_RefillsEnergy()
        {
            yield return Load();
            var lantern = player.GetComponentInChildren<LanternController>();
            lantern.Spend(60f);
            float before = lantern.Energy;
            yield return WalkOnto<EnergyPickup>();
            Assert.Greater(lantern.Energy, before + 20f);
        }

        [UnityTest]
        public IEnumerator Fragment_IsCounted()
        {
            yield return Load();
            yield return WalkOnto<MemoryFragment>();
            Assert.AreEqual(1, GameProgress.FragmentCount);
        }
    }
}
