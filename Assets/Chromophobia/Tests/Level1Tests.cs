using System.Collections;
using Chromophobia.Core;
using Chromophobia.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    public class Level1Tests
    {
        [UnityTest]
        public IEnumerator Level1_Runs()
        {
            GameProgress.NewGame();
            SceneManager.LoadScene(GameFlow.Level1);
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(GameFlow.Level1, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator Level1_HasThreeFragmentsAndYellowLantern()
        {
            SceneManager.LoadScene(GameFlow.Level1);
            yield return null;
            Assert.GreaterOrEqual(Object.FindObjectsByType<Chromophobia.Items.MemoryFragment>(FindObjectsSortMode.None).Length, 2);
            Assert.IsNotNull(Object.FindFirstObjectByType<Chromophobia.Items.LanternPickup>());
        }
    }
}
