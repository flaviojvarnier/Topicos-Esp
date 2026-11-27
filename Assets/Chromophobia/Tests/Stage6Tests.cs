using System.Collections;
using Chromophobia.Core;
using Chromophobia.Enemies;
using Chromophobia.Paint;
using Chromophobia.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    public class Stage6Tests
    {
        private class BlueLamp : MonoBehaviour, ILightSource
        {
            public PaintColor Color => PaintColor.Blue;
            public bool CanPaint => true;
            public void ConsumePaint(float a) { }
            public bool IsPointLit(Vector2 p, out float s) { s = 1f; return Vector2.Distance(p, transform.position) < 1.5f; }
            private void OnEnable() => LightSources.Register(this);
            private void OnDisable() => LightSources.Unregister(this);
        }

        [UnityTest]
        public IEnumerator GreenDoor_OpensWithProjectorPlusBlue()
        {
            SceneManager.LoadScene(GameFlow.Level1);
            yield return null;
            var door = Object.FindFirstObjectByType<ColorDoor>();
            Assert.IsNotNull(door);
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(door.IsOpen, "Só o amarelo do projetor não deve abrir");

            var go = new GameObject("BlueLamp");
            go.transform.position = door.ReceiverPosition;
            go.AddComponent<BlueLamp>();
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(door.IsOpen, "Amarelo do projetor + azul = verde deve abrir");
        }

        [UnityTest]
        public IEnumerator Level2_WalkingColorsWorld_ThenEnd()
        {
            GameProgress.NewGame();
            SceneManager.LoadScene(GameFlow.Level2);
            yield return null;
            var finale = Object.FindFirstObjectByType<FinalColorizer>();
            var player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            player.Teleport(new Vector2(12f, 0f));
            yield return new WaitForSeconds(2.5f);
            Assert.Greater(ColorMaskManager.Instance.GlobalColor, 0.2f, "Andar deveria colorir o mundo");
            player.Teleport(new Vector2(24.5f, 0f));
            float t = 0f;
            while (SceneManager.GetActiveScene().name != GameFlow.End && t < 15f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(GameFlow.End, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator Level1_ExitGoesToLevel2()
        {
            SceneManager.LoadScene(GameFlow.Level1);
            yield return null;
            var exit = Object.FindFirstObjectByType<LevelExit>();
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().Teleport(exit.transform.position);
            float t = 0f;
            while (SceneManager.GetActiveScene().name != GameFlow.Level2 && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(GameFlow.Level2, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator End_Runs()
        {
            SceneManager.LoadScene(GameFlow.End);
            yield return new WaitForSeconds(2f);
        }
    }
}
