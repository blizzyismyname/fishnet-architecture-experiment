using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public partial class Interactor
    {
        private bool TryGetProcessor(IInteractable interactable, out IInteractionProcessor processor)
        {
            for (int i = 0; i < _processors.Count; i++)
            {
                IInteractionProcessor candidate = _processors[i];
                if (candidate == null || !candidate.CanProcess(interactable)) continue;

                processor = candidate;
                return true;
            }

            processor = null;
            return false;
        }

        private bool TryFindInteractable(Vector3 direction, out IInteractable interactable)
        {
            if (Physics.Raycast(_interactorTransform.position,
                    direction,
                    out var hit,
                    _config.MaxDistance,
                    _config.InteractableLayer)
                && hit.collider.TryGetComponent(out interactable)
                && interactable.CanInteract)
                return true;

            interactable = null;
            return false;
        }

        private static bool IsValidDirection(Vector3 direction)
        {
            float sqrMagnitude = direction.sqrMagnitude;
            return float.IsFinite(sqrMagnitude) && sqrMagnitude > MIN_SQR_DIRECTION;
        }
    }
}
