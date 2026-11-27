using Chromophobia.Core;
using Chromophobia.Lantern;
using UnityEngine;

namespace Chromophobia.Player
{
    /// <summary>Ao voltar ao checkpoint: posição, ansiedade zerada e um mínimo de energia na lanterna.</summary>
    public class PlayerRespawn : MonoBehaviour
    {
        [Range(0f, 1f)] [SerializeField] private float minEnergy = 0.4f;

        private void Start()
        {
            if (GameManager.Instance != null) GameManager.Instance.RespawnRequested += OnRespawn;
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null) GameManager.Instance.RespawnRequested -= OnRespawn;
        }

        private void OnRespawn(Vector3 position)
        {
            GetComponent<PlayerController>().Teleport(position);
            GetComponent<PlayerAnxiety>()?.ResetAnxiety();

            var lantern = GetComponentInChildren<LanternController>();
            if (lantern != null)
            {
                float missing = lantern.Settings.maxEnergy * minEnergy - lantern.Energy;
                if (missing > 0f) lantern.AddEnergy(missing);
                lantern.SetPower(true);
            }
            var cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
            if (cam != null) cam.SnapToTarget();
        }
    }
}
