using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>Câmera top-down que segue o alvo com suavização, leve deslocamento para a mira e limites opcionais.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float smoothTime = 0.15f;
        [Tooltip("Desloca a câmera na direção da mira.")]
        [SerializeField] private float lookAhead = 1f;

        [Header("Limites (opcional)")]
        [SerializeField] private bool useBounds;
        [SerializeField] private Rect worldBounds = new Rect(-20, -20, 40, 40);

        private Camera cam;
        private Vector3 velocity;
        private IAimSource aim;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (target != null) aim = target.GetComponent<IAimSource>();
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector2 goal = target.position;
            if (aim != null) goal += aim.AimDirection * lookAhead;

            Vector3 next = Vector3.SmoothDamp(transform.position, new Vector3(goal.x, goal.y, transform.position.z),
                ref velocity, smoothTime);
            transform.position = useBounds ? Clamp(next) : next;
        }

        /// <summary>Pula direto para o alvo (após respawn).</summary>
        public void SnapToTarget()
        {
            if (target == null) return;
            velocity = Vector3.zero;
            Vector3 p = new Vector3(target.position.x, target.position.y, transform.position.z);
            transform.position = useBounds ? Clamp(p) : p;
        }

        private Vector3 Clamp(Vector3 p)
        {
            float h = cam.orthographicSize, w = h * cam.aspect;
            float minX = worldBounds.xMin + w, maxX = worldBounds.xMax - w;
            float minY = worldBounds.yMin + h, maxY = worldBounds.yMax - h;
            p.x = minX > maxX ? worldBounds.center.x : Mathf.Clamp(p.x, minX, maxX);
            p.y = minY > maxY ? worldBounds.center.y : Mathf.Clamp(p.y, minY, maxY);
            return p;
        }
    }

    /// <summary>Qualquer coisa com uma direção de mira normalizada (o jogador).</summary>
    public interface IAimSource
    {
        Vector2 AimDirection { get; }
    }
}
