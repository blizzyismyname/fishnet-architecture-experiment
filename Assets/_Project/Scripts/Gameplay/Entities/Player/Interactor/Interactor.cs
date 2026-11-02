using System;
using FishNet.Connection;
using FishNet.Managing.Timing;
using FishNet.Object;
using FishNet.Transporting;
using Gameplay.Configs;
using Gameplay.Shared;
using Infrastructure;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public class Interactor : NetworkBehaviour
    {
        private const float DIRECTION_SYNC_ANGLE = 1f;
        private const float MIN_SQR_DIRECTION = 0.0001f;

        private Transform _interactorTransform;
        private GameInput _gameInput;
        private InteractorConfig _config;
        private TimeManager _timeManager;

        private bool _isInteracting;
        private bool _isStarted;
        private Vector3 _lastSentDirection;
        private IInteractable _clientTarget;

        private IInteractable _target;
        private Vector3 _targetDirection;

        public event Action<IInteractable> OnInteractionStart;
        public event Action OnInteractionEnd;

        #region Lifecycle

        public void Construct(
            Transform interactorTransform,
            GameInput gameInput,
            InteractorConfig config,
            TimeManager timeManager)
        {
            _interactorTransform = interactorTransform;
            _gameInput = gameInput;
            _config = config;
            _timeManager = timeManager;

            _gameInput.OnInteractStart += HandleInteractStart;
            _gameInput.OnInteractStop += HandleInteractStop;
            _timeManager.OnTick += HandleOnTick;
        }

        public override void OnStopClient()
        {
            _isInteracting = false;
            _isStarted = false;
            _clientTarget = null;
            Unsubscribe();
        }

        public override void OnStopServer()
        {
            ReleaseTarget(false);
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            _gameInput.OnInteractStart -= HandleInteractStart;
            _gameInput.OnInteractStop -= HandleInteractStop;
            _timeManager.OnTick -= HandleOnTick;
        }

        private void HandleOnTick()
        {
            if (IsOwner)
                SyncDirection();

            if (IsServerStarted)
                ValidateTarget();
        }

        #endregion

        #region Client

        private void HandleInteractStart()
        {
            if (!IsOwner || _isInteracting) return;

            Vector3 direction = _interactorTransform.forward;
            if (!TryFindInteractable(direction, out var interactable)) return;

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

            _isInteracting = false;
            _isStarted = false;
            _clientTarget = null;

            if (wasStarted)
                OnInteractionEnd?.Invoke();
        }

        [TargetRpc]
        private void TargetInteractionStartRPC(NetworkConnection _)
        {
            if (!_isInteracting) return;

            _isStarted = true;
            OnInteractionStart?.Invoke(_clientTarget);
        }

        [TargetRpc]
        private void TargetInteractionEndRPC(NetworkConnection _)
        {
            if (!_isInteracting) return;

            FinishInteraction();
        }

        #endregion

        #region Server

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

            _target = interactable;
            _targetDirection = direction;
            interactable.StartInteraction();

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
            IInteractable target = _target;
            if (target == null) return;

            _target = null;

            if (notifyOwner)
                NotifyInteractionEnd();

            target.StopInteraction();
        }

        private void NotifyInteractionEnd()
        {
            if (Owner.IsValid)
                TargetInteractionEndRPC(Owner);
        }

        #endregion

        #region Shared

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

        #endregion
    }
}