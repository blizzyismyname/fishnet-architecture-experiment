using FishNet.Object;
using FishNet.Transporting;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public partial class Interactor
    {
        private IInteractable _target;
        private IInteractionProcessor _activeProcessor;
        private Vector3 _targetDirection;
        
        [ServerRpc]
        private void StartInteractionRPC(Vector3 direction)
        {
            if (!IsValidDirection(direction))
            {
                NotifyInteractionEnd();
                return;
            }

            ReleaseTarget(false);

            direction.Normalize();
            if (!TryFindInteractable(direction, out var interactable))
            {
                NotifyInteractionEnd();
                return;
            }

            if (!TryGetProcessor(interactable, out var processor))
            {
                string targetName = interactable is Component component ? component.name : "unknown";
                Debug.LogWarning($"No interaction processor found for target: {targetName}");
                NotifyInteractionEnd();
                return;
            }

            if (!processor.Process(interactable))
            {
                NotifyInteractionEnd();
                return;
            }

            _target = interactable;
            _targetDirection = direction;
            _activeProcessor = processor;

            TargetInteractionStartRPC(Owner);
        }

        [ServerRpc]
        private void UpdateDirectionRPC(Vector3 direction, Channel _ = Channel.Unreliable)
        {
            if (_target == null || !IsValidDirection(direction)) return;

            _targetDirection = direction.normalized;
        }

        [ServerRpc]
        private void StopInteractionRPC()
        {
            ReleaseTarget(false);
        }

        private void ValidateTarget()
        {
            if (_target == null) return;

            if (!TryFindInteractable(_targetDirection, out var interactable) || interactable != _target)
                ReleaseTarget(true);
        }

        private void ReleaseTarget(bool notifyOwner)
        {
            IInteractionProcessor processor = _activeProcessor;
            if (processor == null) return;

            _target = null;
            _activeProcessor = null;

            if (notifyOwner)
                NotifyInteractionEnd();

            processor.StopProcess();
        }

        private void NotifyInteractionEnd()
        {
            if (Owner.IsValid)
                TargetInteractionEndRPC(Owner);
        }
    }
}
