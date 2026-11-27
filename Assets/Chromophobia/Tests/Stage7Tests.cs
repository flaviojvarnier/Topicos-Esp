using System.Collections;
using Chromophobia.Core;
using Chromophobia.Enemies;
using Chromophobia.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    public class Stage7Tests
    {
        [UnityTest]
        public IEnumerator Menu_Play_LoadsLevel1_WithMusic()
        {
            SceneManager.LoadScene(GameFlow.Menu);
            yield return new WaitForSeconds(0.5f);
            Assert.IsNotNull(MusicPlayer.Instance, "O menu deve iniciar a música");
            Object.FindFirstObjectByType<MainMenu>().OnPlay();
            float t = 0f;
            while (SceneManager.GetActiveScene().name != GameFlow.Level1 && t < 4f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(GameFlow.Level1, SceneManager.GetActiveScene().name);
            Assert.IsNotNull(MusicPlayer.Instance, "A música continua entre cenas");
        }

        [UnityTest]
        public IEnumerator Reveal_PopEffect_RunsWithoutErrors()
        {
            SceneManager.LoadScene("Test_Etapa3");
            yield return null;
            var doctor = Object.FindFirstObjectByType<PlagueDoctor>();
            doctor.Reveal();
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(doctor.IsRevealed);
            Assert.AreEqual(1f, doctor.transform.Find("RealPerson").localScale.x, 0.05f);
        }
    }
}
