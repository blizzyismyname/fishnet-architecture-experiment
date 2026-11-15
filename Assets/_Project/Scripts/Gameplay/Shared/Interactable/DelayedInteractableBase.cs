using System;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

namespace Gameplay.Shared
{
    /// <summary>
    /// Server-owned delayed interaction. The server runs the countdown and publishes
    /// it through a SyncVar; clients only read <see cref="InteractionProgress"/>, which
    /// is interpolated between updates so a progress bar stays smooth at a fraction of
    /// the tick rate.
    /// </summary>
    public abstract class DelayedInteractableBase : NetworkBehaviour, IDelayedInteractable
    {
        [SerializeField] private float _interactionDuration = 2f;

        private readonly FloatSyncVar _progress = new();
        private readonly SyncVar<bool> _isOccupied = new();

        private bool _isInteracting;

        public event Action OnInteractionComplete;

        public float InteractionDuration => _interactionDuration;

        public float InteractionProgress => IsServerStarted ? _progress.Value : _progress.InterpolatedValue();

        public bool CanInteract => IsSpawned && !_isOccupied.Value;

        public void StartInteraction()
        {
            if (!IsServerStarted || _isInteracting) return;

            _progress.Value = 0f;
            _isOccupied.Value = true;
            _isInteracting = true;
        }

        public void StopInteraction()
        {
            if (!IsServerStarted || !_isInteracting) return;

            _isInteracting = false;
            _isOccupied.Value = false;
            _progress.Value = 0f;
        }

        private void Update()
        {
            if (!IsServerStarted || !_isInteracting) return;

            if (_interactionDuration <= 0f)
            {
                Complete();
                return;
            }

            _progress.Value = Mathf.Min(1f, _progress.Value + Time.deltaTime / _interactionDuration);
            if (_progress.Value >= 1f)
                Complete();
        }

        /// <summary>
        /// Frees the interactable immediately but leaves the bar full, so clients can
        /// still observe the completion instead of seeing it snap back to zero in the
        /// same tick. The next <see cref="StartInteraction"/> clears it.
        /// </summary>
        private void Complete()
        {
            _isInteracting = false;
            _isOccupied.Value = false;

            OnInteractionComplete?.Invoke();
        }
    }
}
