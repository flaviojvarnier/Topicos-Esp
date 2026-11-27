using Chromophobia.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Chromophobia.Paint
{
    /// <summary>
    /// Porta que abre quando a mistura EXATA de cores chega à gema (Verde = fachos Amarelo e Azul juntos)
    /// por um instante. A gema mostra a cor que está recebendo.
    /// </summary>
    public class ColorDoor : MonoBehaviour
    {
        [SerializeField] private PaintColor required = PaintColor.Green;
        [SerializeField] private float holdTime = 0.6f;
        [SerializeField] private Transform receiver;
        [SerializeField] private SpriteRenderer gem;
        [SerializeField] private SpriteRenderer door;

        public bool IsOpen { get; private set; }
        public PaintColor Required => required;
        public Vector2 ReceiverPosition => receiver != null ? (Vector2)receiver.position : (Vector2)transform.position;

        private float timer;
        private float fade = 1f;

        public void Configure(PaintColor c, Transform receiverPoint, SpriteRenderer gemRenderer, SpriteRenderer doorRenderer)
        {
            required = c;
            receiver = receiverPoint;
            gem = gemRenderer;
            door = doorRenderer;
        }

        private void Update()
        {
            if (IsOpen)
            {
                if (door != null && fade > 0f)
                {
                    fade = Mathf.MoveTowards(fade, 0f, Time.deltaTime);
                    Color c = door.color;
                    c.a = fade;
                    door.color = c;
                }
                return;
            }

            PaintColor mix = LightSources.ColorAt(ReceiverPosition, out bool lit, out _);
            if (gem != null) gem.color = lit ? mix.ToColor() : new Color(0.25f, 0.25f, 0.25f);
            timer = lit && mix == required ? timer + Time.deltaTime : 0f;
            if (timer >= holdTime) Open();
        }

        public void Open()
        {
            IsOpen = true;
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
            foreach (ShadowCaster2D s in GetComponentsInChildren<ShadowCaster2D>()) s.enabled = false;
            if (door != null)
            {
                Bounds b = door.bounds;
                ColorMaskManager.Instance?.FillRect(new Rect(b.min - Vector3.one * 2f, b.size + Vector3.one * 4f));
            }
            ColorBurst.Spawn(ReceiverPosition, required.ToColor(), 5f, 2.5f, 1.8f);
            GameEvents.ShowMessage("Amarelo e azul... verde. A porta se abriu.");
        }
    }
}
