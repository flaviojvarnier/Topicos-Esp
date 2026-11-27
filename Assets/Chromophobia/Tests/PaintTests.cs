using System.Collections;
using Chromophobia.Core;
using Chromophobia.Paint;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    /// <summary>Testa a tinta sem depender do mouse: uma "lâmpada" de teste ilumina tudo num raio.</summary>
    public class PaintTests
    {
        private class TestLight : MonoBehaviour, ILightSource
        {
            public PaintColor color = PaintColor.Yellow;
            public float radius = 6f;
            public PaintColor Color => color;
            public bool CanPaint => true;
            public void ConsumePaint(float amount) { }
            public bool IsPointLit(Vector2 p, out float s)
            {
                float d = Vector2.Distance(p, transform.position);
                s = 1f;
                return d <= radius;
            }
            private void OnEnable() => LightSources.Register(this);
            private void OnDisable() => LightSources.Unregister(this);
        }

        private static TestLight Lamp(Vector2 pos, PaintColor c, float radius)
        {
            var go = new GameObject("TestLamp");
            go.transform.position = pos;
            var l = go.AddComponent<TestLight>();
            l.color = c;
            l.radius = radius;
            return l;
        }

        private static PaintZone FindZone(string name)
        {
            foreach (PaintZone z in Object.FindObjectsByType<PaintZone>(FindObjectsSortMode.None))
                if (z.name == name) return z;
            return null;
        }

        [UnityTest]
        public IEnumerator YellowLight_RestoresYellowZone()
        {
            SceneManager.LoadScene("Test_Etapa2");
            yield return null;
            PaintZone mural = FindZone("PaintZone_Mural");
            Assert.IsNotNull(mural);
            Lamp(mural.transform.position, PaintColor.Yellow, 7f);
            float t = 0f;
            while (!mural.IsRestored && t < 10f) { t += Time.deltaTime; yield return null; }
            Assert.IsTrue(mural.IsRestored, "A luz amarela deveria colorir a zona amarela");
        }

        [UnityTest]
        public IEnumerator WrongColor_DoesNotPaint()
        {
            SceneManager.LoadScene("Test_Etapa2");
            yield return null;
            PaintZone mural = FindZone("PaintZone_Mural");
            Lamp(mural.transform.position, PaintColor.Blue, 7f);
            yield return new WaitForSeconds(3f);
            Assert.IsFalse(mural.IsRestored);
            Assert.Less(mural.Progress, 0.01f);
        }

        [UnityTest]
        public IEnumerator YellowLight_RevealsHiddenBridge()
        {
            SceneManager.LoadScene("Test_Etapa2");
            yield return null;
            var bridge = Object.FindFirstObjectByType<HiddenPath>();
            Lamp(bridge.transform.position, PaintColor.Yellow, 3f);
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(bridge.IsRevealed);
        }
    }
}
