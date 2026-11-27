using Chromophobia.Core;
using UnityEngine;

namespace Chromophobia.Player
{
    /// <summary>
    /// Movimento top-down do Emitê: andar, correr (só mais rápido) e agachar (segurar C/Ctrl).
    /// Também calcula a direção da mira pelo mouse (usada pela lanterna e pela câmera). Sem combate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IAimSource
    {
        [SerializeField] private InputReader input;
        [SerializeField] private MovementSettings settings;
        [Tooltip("Corpo que encolhe ao agachar.")]
        [SerializeField] private Transform bodyVisual;
        [Tooltip("Pivô girado para a mira (segura o 'nariz' e a lanterna).")]
        [SerializeField] private Transform aimPivot;

        public bool IsCrouching { get; private set; }
        public bool IsRunning { get; private set; }
        public Vector2 AimDirection { get; private set; } = Vector2.right;

        /// <summary>Falso para congelar o jogador (cutscene, final).</summary>
        public bool InputEnabled { get; set; } = true;

        private Rigidbody2D body;
        private Camera cam;
        private Vector2 desiredVelocity;
        private Vector3 bodyBaseScale = Vector3.one;

        private bool CanAct => InputEnabled && (GameManager.Instance == null || GameManager.Instance.IsPlaying);

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            cam = Camera.main;
            if (bodyVisual != null) bodyBaseScale = bodyVisual.localScale;
        }

        private void OnEnable() { if (input != null) input.Enable(); }
        private void OnDisable() { if (input != null) input.Disable(); }

        private void Update()
        {
            if (settings == null || input == null || Time.timeScale <= 0f) return;

            Vector2 move = CanAct ? Vector2.ClampMagnitude(input.Move, 1f) : Vector2.zero;
            IsCrouching = CanAct && input.CrouchHeld;
            IsRunning = CanAct && !IsCrouching && input.RunHeld && move.sqrMagnitude > 0.01f;

            float speed = IsCrouching ? settings.crouchSpeed : IsRunning ? settings.runSpeed : settings.walkSpeed;
            desiredVelocity = move * speed;

            if (CanAct) UpdateAim();
            UpdateVisuals();
        }

        private void FixedUpdate()
        {
            if (settings == null) return;
            float rate = desiredVelocity.sqrMagnitude > 0.0001f ? settings.acceleration : settings.deceleration;
            body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, desiredVelocity, rate * Time.fixedDeltaTime);
        }

        private void UpdateAim()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            Vector2 dir = (Vector2)(cam.ScreenToWorldPoint(input.AimScreenPosition) - transform.position);
            if (dir.sqrMagnitude > 0.0001f) AimDirection = dir.normalized;
        }

        private void UpdateVisuals()
        {
            if (aimPivot != null)
                aimPivot.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg);
            if (bodyVisual != null)
            {
                Vector3 target = IsCrouching ? bodyBaseScale * settings.crouchVisualScale : bodyBaseScale;
                bodyVisual.localScale = Vector3.Lerp(bodyVisual.localScale, target, 15f * Time.deltaTime);
            }
        }

        /// <summary>Move o jogador instantaneamente e zera a velocidade (checkpoints).</summary>
        public void Teleport(Vector2 position)
        {
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            desiredVelocity = Vector2.zero;
        }
    }
}
