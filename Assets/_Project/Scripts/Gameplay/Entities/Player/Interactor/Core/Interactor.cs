using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Managing.Timing;
using FishNet.Object;
using FishNet.Transporting;
using Gameplay.Configs;
using Infrastructure;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Network boundary for interaction. Owns the RPCs, which FishNet requires to
    /// live on a NetworkBehaviour, plus the session flags those RPCs gate on.
    /// Targeting and processor lifetime are delegated to plain classes.
    /// </summary>
    public class Interactor : NetworkBehaviour
    {
        private const float DIRECTION_SYNC_ANGLE = 1f;

        [SerializeField] private Transform _interactorTransform;
        [SerializeReference] private List<IInteractionProcessor> _processors = new();

        private GameInput _gameInput;
        private TimeManager _timeManager;
        private TargetResolver _resolver;
        private InteractionDispatcher _dispatcher;
        private readonly InteractionEvents _events = new();

        private bool _isInteracting;
        private bool _isStarted;
        private Vector3 _lastSentDirection;
        private Vector3 _targetDirection;
        private Gameplay.Shared.IInteractable _clientTarget;

        /// <summary>
        /// Typed event source for visuals. Subscribe here to react to interaction
        /// start/end for a specific interactable type.
        /// </summary>
        public InteractionStream<T> Stream<T>() where T : class, Gameplay.Shared.IInteractable
        {
            return _events.GetStream<T>();
        }

        public void Construct(
            GameInput gameInput,
            InteractorConfig config,
            TimeManager timeManager,
            ViewAngles viewAngles)
        {
            _gameInput = gameInput;
            _timeManager = timeManager;
            _resolver = new TargetResolver(config, _interactorTransform, viewAngles);
            _dispatcher = new InteractionDispatcher(_processors);

            _gameInput.OnInteractStart += HandleInteractStart;
            _gameInput.OnInteractStop += HandleInteractStop;
            _timeManager.OnTick += HandleOnTick;
        }

        public override void OnStopClient()
        {
            if (_isInteracting)
                FinishInteraction();

            Unsubscribe();
        }

        public override void OnStopServer()
        {
            ReleaseTarget(false);
            _dispatcher?.Dispose();
            _events.Dispose();
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (_gameInput != null)
            {
                _gameInput.OnInteractStart -= HandleInteractStart;
                _gameInput.OnInteractStop -= HandleInteractStop;
            }

            if (_timeManager != null)
                _timeManager.OnTick -= HandleOnTick;
        }

        private void HandleOnTick()
        {
            if (IsOwner)
                SyncDirection();

            if (IsServerStarted)
                ValidateTarget();
        }

        #region Client

        private void HandleInteractStart()
        {
            if (!IsOwner || _isInteracting) return;

            Vector3 direction = _resolver.LookDirection;
            if (!TargetResolver.IsValidDirection(direction)) return;
            if (!_resolver.TryResolve(direction, out var target)) return;
            if (!target.CanInteract) return;
            if (!_dispatcher.CanProcess(target)) return;

            _isInteracting = true;
            _isStarted = false;
            _clientTarget = target;
            _lastSentDirection = direction;
            StartInteractionRPC(direction);
        }

        private void HandleInteractStop()
        {
            if (!IsOwner || !_isInteracting) return;

            StopInteractionRPC();
            FinishInteraction();
        }

        private void FinishInteraction()
        {
            bool wasStarted = _isStarted;
            Gameplay.Shared.IInteractable target = _clientTarget;

            _isInteracting = false;
            _isStarted = false;
            _clientTarget = null;

            if (wasStarted)
                _events.PublishEnded(_clientTarget);
        }

        private void SyncDirection()
        {
            if (!_isInteracting) return;

            Vector3 direction = _resolver.LookDirection;
            if (Vector3.Angle(direction, _lastSentDirection) < DIRECTION_SYNC_ANGLE) return;

            _lastSentDirection = direction;
            UpdateDirectionRPC(direction);
        }

        [TargetRpc]
        private void TargetInteractionStartRPC(NetworkConnection _)
        {
            if (!_isInteracting) return;

            _isStarted = true;
            _events.PublishStarted(_clientTarget);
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
            if (!TargetResolver.IsValidDirection(direction))
            {
                NotifyInteractionEnd();
                return;
            }

            ReleaseTarget(false);

            direction.Normalize();
            if (!_resolver.TryResolve(direction, out var target)
                || !target.CanInteract
                || !_dispatcher.TryBegin(target))
            {
                NotifyInteractionEnd();
                return;
            }

            _targetDirection = direction;
            TargetInteractionStartRPC(Owner);
        }

        [ServerRpc]
        private void UpdateDirectionRPC(Vector3 direction, Channel _ = Channel.Unreliable)
        {
            if (!TargetResolver.IsValidDirection(direction)) return;

            _targetDirection = direction.normalized;
        }

        [ServerRpc]
        private void StopInteractionRPC()
        {
            ReleaseTarget(false);
        }

        private void ValidateTarget()
        {
            if (!_dispatcher.HasActive)
                return;

            if (!_resolver.TryResolve(_targetDirection, out var target) || !_dispatcher.IsStillValid(target))
                ReleaseTarget(true);
        }

        private void ReleaseTarget(bool notifyOwner)
        {
            if (_dispatcher == null || !_dispatcher.HasActive) return;

            if (notifyOwner)
                NotifyInteractionEnd();

            _dispatcher.End();
        }

        private void NotifyInteractionEnd()
        {
            if (Owner.IsValid)
                TargetInteractionEndRPC(Owner);
        }

        #endregion
    }
}
