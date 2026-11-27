using Chromophobia.Core;
using Chromophobia.Lantern;
using Chromophobia.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Chromophobia.Enemies
{
    /// <summary>
    /// Doutor da Peste (na verdade, uma pessoa comum). Sem violência.
    /// - Patrulha entre pontos.
    /// - OLHAR para ele (mira do Emitê apontada, na tela) enche a ansiedade; estar perto também.
    ///   Agachado (cabeça baixa) a ansiedade sobe bem menos.
    /// - Facho CONCENTRADO por um instante revela a pessoa real: ela fala, fica parada alguns segundos
    ///   e o Emitê se acalma um pouco.
    /// - Luz AZUL desacelera.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlagueDoctor : MonoBehaviour
    {
        [Header("Patrulha")]
        [SerializeField] private Vector2[] patrolPoints;
        [SerializeField] private float speed = 1.4f;
        [SerializeField] private float waitAtPoint = 1.2f;
        [Range(0f, 1f)] [SerializeField] private float blueSlow = 0.35f;

        [Header("Ansiedade")]
        [SerializeField] private float gazeRange = 9f;
        [SerializeField] private float gazeHalfAngle = 30f;
        [SerializeField] private float anxietyWhenLooked = 14f;
        [SerializeField] private float presenceRadius = 2.5f;
        [SerializeField] private float anxietyPresence = 10f;
        [SerializeField] private float contactRadius = 0.7f;
        [SerializeField] private float contactAnxiety = 25f;
        [Tooltip("Multiplicador da ansiedade quando o Emitê está agachado (cabeça baixa).")]
        [Range(0f, 1f)] [SerializeField] private float crouchFactor = 0.35f;

        [Header("Revelação")]
        [SerializeField] private float revealTime = 0.5f;
        [SerializeField] private float revealDuration = 5f;
        [SerializeField] private float calmOnReveal = 15f;
        [SerializeField] private string[] lines = { "Ei... você está bem?", "Oi! Precisa de ajuda?", "Boa noite! Tudo certo?" };

        [Header("Visual")]
        [SerializeField] private GameObject monster;
        [SerializeField] private GameObject person;
        [SerializeField] private GameObject bubble;
        [SerializeField] private Text bubbleText;

        public bool IsRevealed { get; private set; }
        public bool IsLookedAt { get; private set; }
        /// <summary>0..1 do progresso da revelação (para efeitos visuais).</summary>
        public float RevealProgress => revealTime > 0f ? revealTimer / revealTime : 0f;

        private Rigidbody2D body;
        private PlayerController player;
        private PlayerAnxiety anxiety;
        private Camera cam;
        private int index;
        private float waitTimer, revealTimer, revealedTimer, contactTimer;
        private Vector2 start;
        private SpriteRenderer[] flipRenderers;
        private Vector3 monsterBasePos;
        private Light2D personGlow;
        private float personGlowBase, popTimer;
        private const float PopDuration = 0.8f;
        private static int wallMask;

        public void Configure(Vector2[] points, GameObject monsterVisual, GameObject personVisual, GameObject bubbleRoot, Text text)
        {
            patrolPoints = points;
            monster = monsterVisual;
            person = personVisual;
            bubble = bubbleRoot;
            bubbleText = text;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            start = transform.position;
            wallMask = LayerMask.GetMask("Wall");
            flipRenderers = GetComponentsInChildren<SpriteRenderer>(true);
            if (monster != null) monsterBasePos = monster.transform.localPosition;
            if (person != null)
            {
                personGlow = person.GetComponentInChildren<Light2D>(true);
                if (personGlow != null) personGlowBase = personGlow.intensity;
            }
        }

        private void Start()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) { player = p.GetComponent<PlayerController>(); anxiety = p.GetComponent<PlayerAnxiety>(); }
            cam = Camera.main;
            if (GameManager.Instance != null) GameManager.Instance.RespawnRequested += OnRespawn;
            SetRevealed(false);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null) GameManager.Instance.RespawnRequested -= OnRespawn;
        }

        private bool Playing => GameManager.Instance == null || GameManager.Instance.IsPlaying;

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (contactTimer > 0f) contactTimer -= dt;

            if (IsRevealed)
            {
                UpdatePop(dt);
                revealedTimer -= dt;
                if (revealedTimer <= 0f) SetRevealed(false);
                return;
            }

            UpdateReveal(dt);
            // Enquanto o facho concentrado "queima" a ilusão, o monstro treme.
            if (monster != null)
                monster.transform.localPosition = monsterBasePos + (Vector3)(Random.insideUnitCircle * 0.06f * RevealProgress);
            if (!Playing || player == null || anxiety == null) return;

            float factor = player.IsCrouching ? crouchFactor : 1f;
            Vector2 toMe = (Vector2)transform.position - (Vector2)player.transform.position;

            IsLookedAt = IsBeingLookedAt(toMe);
            if (IsLookedAt) anxiety.AddPerSecond(anxietyWhenLooked * factor);
            if (toMe.magnitude < presenceRadius) anxiety.AddPerSecond(anxietyPresence * factor);
            if (toMe.magnitude < contactRadius && contactTimer <= 0f)
            {
                contactTimer = 1.5f;
                anxiety.AddInstant(contactAnxiety);
            }
        }

        private void FixedUpdate()
        {
            if (IsRevealed || !Playing || patrolPoints == null || patrolPoints.Length == 0) return;
            if (waitTimer > 0f) { waitTimer -= Time.fixedDeltaTime; return; }

            Vector2 target = patrolPoints[index];
            float s = speed * (IsLitByBlue() ? blueSlow : 1f);
            Vector2 next = Vector2.MoveTowards(body.position, target, s * Time.fixedDeltaTime);
            float dx = next.x - body.position.x;
            if (Mathf.Abs(dx) > 0.0001f) foreach (SpriteRenderer sr in flipRenderers) sr.flipX = dx < 0f;
            body.MovePosition(next);

            if (Vector2.Distance(next, target) < 0.05f)
            {
                index = (index + 1) % patrolPoints.Length;
                waitTimer = waitAtPoint;
            }
        }

        private bool IsBeingLookedAt(Vector2 toMe)
        {
            if (toMe.magnitude > gazeRange || Vector2.Angle(player.AimDirection, toMe) > gazeHalfAngle) return false;
            if (cam != null)
            {
                Vector3 vp = cam.WorldToViewportPoint(transform.position);
                if (vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) return false;
            }
            return !Physics2D.Linecast(player.transform.position, transform.position, wallMask);
        }

        private bool IsLitByBlue()
        {
            foreach (LanternController l in LanternController.Active)
                if (l.Color == PaintColor.Blue && l.IsPointLit(transform.position, out _)) return true;
            return false;
        }

        private void UpdateReveal(float dt)
        {
            bool focused = false;
            foreach (LanternController l in LanternController.Active)
                if (l.IsPointInFocusedBeam((Vector2)transform.position + Vector2.up * 0.3f)) { focused = true; break; }
            revealTimer = focused ? revealTimer + dt : Mathf.Max(0f, revealTimer - dt);
            if (revealTimer >= revealTime) Reveal();
        }

        private void UpdatePop(float dt)
        {
            if (popTimer <= 0f) return;
            popTimer -= dt;
            float k = 1f - Mathf.Clamp01(popTimer / PopDuration);
            // Pulso de luz quente e "pop" de escala quando a pessoa real aparece.
            if (personGlow != null) personGlow.intensity = Mathf.Lerp(personGlowBase * 4f, personGlowBase, k);
            if (person != null) person.transform.localScale = Vector3.one * Mathf.Lerp(1.25f, 1f, Mathf.SmoothStep(0f, 1f, k));
        }

        public void Reveal()
        {
            popTimer = PopDuration;
            revealTimer = 0f;
            revealedTimer = revealDuration;
            SetRevealed(true);
            if (bubbleText != null && lines.Length > 0) bubbleText.text = lines[Random.Range(0, lines.Length)];
            anxiety?.AddInstant(-calmOnReveal);
        }

        private void SetRevealed(bool revealed)
        {
            IsRevealed = revealed;
            if (monster != null) { monster.SetActive(!revealed); monster.transform.localPosition = monsterBasePos; }
            if (person != null) person.SetActive(revealed);
            if (bubble != null) bubble.SetActive(revealed);
        }

        private void OnRespawn(Vector3 _)
        {
            body.position = start;
            transform.position = start;
            index = 0;
            waitTimer = 0f;
            revealTimer = 0f;
            SetRevealed(false);
        }

        private void OnDrawGizmosSelected()
        {
            if (patrolPoints == null) return;
            Gizmos.color = Color.red;
            for (int i = 0; i < patrolPoints.Length; i++)
                Gizmos.DrawLine(patrolPoints[i], patrolPoints[(i + 1) % patrolPoints.Length]);
        }
    }
}
