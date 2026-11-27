using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chromophobia.Core
{
    /// <summary>
    /// Envolve o asset de input (ChromophobiaControls). Os scripts leem valores e eventos daqui,
    /// então os bindings podem mudar sem mexer em código. Ações buscadas por nome ("Player/Move").
    /// </summary>
    [CreateAssetMenu(fileName = "InputReader", menuName = "Chromophobia/Input Reader")]
    public class InputReader : ScriptableObject
    {
        public const string MapName = "Player";

        /// <summary>Ações esperadas. O builder recria o asset se faltar alguma.</summary>
        public static readonly string[] RequiredActions =
            { "Move", "Aim", "Run", "Crouch", "ToggleLantern", "Focus", "Pause", "CycleColor", "Color1", "Color2", "Color3" };

        [SerializeField] private InputActionAsset actions;

        private InputAction move, aim, run, crouch, focus;
        private bool initialized;
        private int enableCount;

        public Vector2 Move => move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        /// <summary>Posição do mouse em pixels de tela.</summary>
        public Vector2 AimScreenPosition => aim != null ? aim.ReadValue<Vector2>() : Vector2.zero;
        public bool RunHeld => run != null && run.IsPressed();
        public bool CrouchHeld => crouch != null && crouch.IsPressed();
        public bool FocusHeld => focus != null && focus.IsPressed();

        public event Action ToggleLanternPressed;
        public event Action PausePressed;
        /// <summary>+1 / -1 (roda do mouse).</summary>
        public event Action<int> CycleColorPressed;
        /// <summary>0..2 (teclas 1..3).</summary>
        public event Action<int> SelectColorPressed;

        /// <summary>Habilitação com contagem: vários componentes podem chamar.</summary>
        public void Enable()
        {
            Initialize();
            if (!initialized) return;
            enableCount++;
            actions.FindActionMap(MapName, true).Enable();
        }

        public void Disable()
        {
            if (!initialized) return;
            enableCount = Mathf.Max(0, enableCount - 1);
            if (enableCount == 0) actions.FindActionMap(MapName, true).Disable();
        }

        private void Initialize()
        {
            if (initialized) return;
            if (actions == null)
            {
                Debug.LogError($"[InputReader] '{name}' sem InputActionAsset.", this);
                return;
            }

            InputActionMap map = actions.FindActionMap(MapName, true);
            move = map.FindAction("Move", true);
            aim = map.FindAction("Aim", true);
            run = map.FindAction("Run", true);
            crouch = map.FindAction("Crouch", true);
            focus = map.FindAction("Focus", true);

            map.FindAction("ToggleLantern", true).performed += _ => ToggleLanternPressed?.Invoke();
            map.FindAction("Pause", true).performed += _ => PausePressed?.Invoke();
            map.FindAction("CycleColor", true).performed += ctx =>
            {
                float v = ctx.ReadValue<float>();
                if (Mathf.Abs(v) > 0.1f) CycleColorPressed?.Invoke(v > 0 ? 1 : -1);
            };
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                map.FindAction("Color" + (i + 1), true).performed += _ => SelectColorPressed?.Invoke(index);
            }
            initialized = true;
        }

        // ScriptableObjects sobrevivem entre Plays no Editor: zera o estado ao recarregar.
        private void OnEnable() { initialized = false; enableCount = 0; }

        private void OnDisable()
        {
            if (initialized && actions != null) actions.FindActionMap(MapName)?.Disable();
            initialized = false;
            enableCount = 0;
        }
    }
}
