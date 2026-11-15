using FishNet.Object;
using FishNet.Object.Synchronizing;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay
{
    public class DelayedInteractable : NetworkBehaviour, IDelayedInteractable
    {
        [SerializeField] private float _interactionDuration = 2f;

        private readonly SyncVar<bool> _canInteract = new(true);
        private float _currentProgress;
        private bool _isInteracting;

        public float InteractionProgress => _currentProgress;
        public float InteractionDuration => _interactionDuration;
        public bool CanInteract => _canInteract.Value;

        public void StartInteraction()
        {
            if (!IsServerStarted) return;

            _isInteracting = true;
            _canInteract.Value = false;
        }

        public void StopInteraction()
        {
            if (!IsServerStarted) return;

            _isInteracting = false;
            _currentProgress = 0f;
            _canInteract.Value = true;
        }

        private void Update()
        {
            if (!IsServerStarted) return;
            if (!_isInteracting) return;

            if (_interactionDuration <= 0f)
            {
                _currentProgress = 1f;
                CompleteInteraction();
                return;
            }

            _currentProgress += Time.deltaTime / _interactionDuration;

            if (_currentProgress >= 1f)
            {
                _currentProgress = 1f;
                CompleteInteraction();
            }
        }

        private void CompleteInteraction()
        {
            _isInteracting = false;
            _canInteract.Value = true;
        }
    }
}