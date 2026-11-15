using Gameplay.Configs;
using Gameplay.Shared;
using UnityEngine;
using Utils;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Resolves what the player is aiming at. Holds no network state: the same
    /// instance is used for the optimistic client check and the authoritative
    /// server check.
    /// </summary>
    public sealed class TargetResolver
    {
        private const float MIN_SQR_DIRECTION = 0.0001f;

        private readonly InteractorConfig _config;
        private readonly Transform _origin;
        private readonly ViewAngles _viewAngles;

        public TargetResolver(InteractorConfig config, Transform origin, ViewAngles viewAngles)
        {
            _config = config;
            _origin = origin;
            _viewAngles = viewAngles;
        }

        public Vector3 LookDirection => VectorUtils.DirectionFromPitchYaw(_viewAngles.Pitch, _viewAngles.Yaw);

        public bool TryResolve(Vector3 direction, out IInteractable interactable)
        {
            if (Physics.Raycast(_origin.position,
                    direction,
                    out var hit,
                    _config.MaxDistance,
                    _config.InteractableLayer)
                && hit.collider.TryGetComponent(out interactable))
                return true;

            interactable = null;
            return false;
        }

        public static bool IsValidDirection(Vector3 direction)
        {
            float sqrMagnitude = direction.sqrMagnitude;
            return float.IsFinite(sqrMagnitude) && sqrMagnitude > MIN_SQR_DIRECTION;
        }
    }
}
