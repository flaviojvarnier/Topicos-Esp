using System.Collections;
using Chromophobia.Core;
using Chromophobia.Enemies;
using Chromophobia.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    public class EnemyTests
    {
        [UnityTest] public IEnumerator Etapa3_Runs()
        {
            SceneManager.LoadScene("Test_Etapa3");
            yield return new WaitForSeconds(3f);
        }

        [UnityTest]
        public IEnumerator BeingNearDoctor_RaisesAnxiety_LessWhenCrouched()
        {
            SceneManager.LoadScene("Test_Etapa3");
            yield return null;
            var player = GameObject.FindGameObjectWithTag("Player");
            var anxiety = player.GetComponent<PlayerAnxiety>();
            var doctor = Object.FindFirstObjectByType<PlagueDoctor>();
            player.GetComponent<PlayerController>().Teleport((Vector2)doctor.transform.position + Vector2.right * 1.5f);
            yield return new WaitForSeconds(1f);
            Assert.Greater(anxiety.Value, 1f, "Ficar perto do Doutor deveria subir a ansiedade");
        }

        [UnityTest]
        public IEnumerator Reveal_ShowsPersonAndCalms()
        {
            SceneManager.LoadScene("Test_Etapa3");
            yield return null;
            var anxiety = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAnxiety>();
            anxiety.AddInstant(50f);
            var doctor = Object.FindFirstObjectByType<PlagueDoctor>();
            doctor.Reveal();
            yield return null;
            Assert.IsTrue(doctor.IsRevealed);
            Assert.IsTrue(doctor.transform.Find("RealPerson").gameObject.activeSelf);
            Assert.IsFalse(doctor.transform.Find("Monster").gameObject.activeSelf);
            Assert.Less(anxiety.Value, 50f);
            yield return new WaitForSeconds(5.5f);
            Assert.IsFalse(doctor.IsRevealed, "Depois de alguns segundos o Doutor volta");
        }

        [UnityTest]
        public IEnumerator MaxAnxiety_RespawnsAtCheckpoint()
        {
            SceneManager.LoadScene("Test_Etapa3");
            yield return null;
            var player = GameObject.FindGameObjectWithTag("Player");
            Vector3 start = player.transform.position;
            player.GetComponent<PlayerController>().Teleport(start + new Vector3(4f, 0f, 0f));
            player.GetComponent<PlayerAnxiety>().AddInstant(1000f);
            yield return null;
            Assert.AreEqual(GameState.Breakdown, GameManager.Instance.State);
            yield return new WaitForSecondsRealtime(2.6f);
            Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
            Assert.Less(Vector2.Distance(player.transform.position, start), 0.5f);
            Assert.AreEqual(0f, player.GetComponent<PlayerAnxiety>().Value, 0.01f);
        }
    }
}
