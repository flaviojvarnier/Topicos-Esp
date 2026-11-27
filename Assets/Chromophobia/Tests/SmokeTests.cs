using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    /// <summary>
    /// Cada cena roda alguns segundos sem erros/exceções (o Unity falha o teste em qualquer erro no Console).
    /// Window > General > Test Runner > PlayMode.
    /// </summary>
    public class SmokeTests
    {
        private static IEnumerator Run(string scene, float seconds)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
            yield return new WaitForSeconds(seconds);
        }

        [UnityTest] public IEnumerator Etapa1_Runs() => Run("Test_Etapa1", 2f);
        [UnityTest] public IEnumerator Etapa2_Runs() => Run("Test_Etapa2", 2f);
    }
}
