using FishNet.Connection;
using FishNet.Object;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public partial class Interactor
    {
        private bool _isInteracting;
        private bool _isStarted;
        private Vector3 _lastSentDirection;
        private IInteractable _clientTarget;
        
        private void HandleInteractStart()
        {
            if (!IsOwner || _isInteracting) return;

            Vector3 direction = _interactorTransform.forward;
            if (!TryFindInteractable(direction, out var interactable)) return;
            if (!TryGetProcessor(interactable, out _)) return;

            _isInteracting = true;
            _clientTarget = interactable;
            _lastSentDirection = direction;
            StartInteractionRPC(direction);
        }

        private void HandleInteractStop()
        {
            if (!IsOwner || !_isInteracting) return;

            StopInteractionRPC();
            FinishInteraction();
        }

        private void SyncDirection()
        {
            if (!_isInteracting) return;

            Vector3 direction = _interactorTransform.forward;
            if (Vector3.Angle(direction, _lastSentDirection) < DIRECTION_SYNC_ANGLE) return;

            _lastSentDirection = direction;
            UpdateDirectionRPC(direction);
        }

        private void FinishInteraction()
        {
            bool wasStarted = _isStarted;
            IInteractable target = _clientTarget;

            _isInteracting = false;
            _isStarted = false;
            _clientTarget = null;

            if (wasStarted)
                PublishEnded(target);
        }

        private void PublishStarted(IInteractable target)
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                IInteractionStream stream = _streams[i];
                if (stream.Accepts(target))
                    stream.PublishStarted(target);
            }
        }

        private void PublishEnded(IInteractable target)
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                IInteractionStream stream = _streams[i];
                if (stream.Accepts(target))
                    stream.PublishEnded();
            }
        }

        [TargetRpc]
        private void TargetInteractionStartRPC(NetworkConnection _)
        {
            if (!_isInteracting) return;

            _isStarted = true;
            PublishStarted(_clientTarget);
        }

        [TargetRpc]
        private void TargetInteractionEndRPC(NetworkConnection _)
        {
            if (!_isInteracting) return;

            FinishInteraction();
        }
    }
}
