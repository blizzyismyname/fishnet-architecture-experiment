using System.Collections.Generic;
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
    /// <summary>
    /// Network boundary for interaction. Owns the RPCs, which FishNet requires to
    /// live on a NetworkBehaviour, plus the server-side session. The client flow
    /// lives in <see cref="InteractionStateMachine"/>: this class only forwards
    /// input signals to it and obeys the server. The server side mirrors it with
    /// a plain active/inactive session rather than a second state machine, since
    /// a delayed interaction is its only lasting state.
    /// </summary>
    public class Interactor : NetworkBehaviour, IInteractionTransport
    {
        [SerializeField] private Transform _interactorTransform;
        [SerializeReference] private List<IInstantInteractionProcessor> _instantProcessors = new();
        [SerializeReference] private List<IDelayedInteractionProcessor> _delayedProcessors = new();

        private GameInput _gameInput;
        private TimeManager _timeManager;
        private TargetResolver _resolver;
        private InstantInteractor _instant;
        private DelayedInteractor _delayed;
        private InteractionEvents _events = new();
        private InteractionStateMachine _machine;

        /// <summary>
        /// Typed event source for visuals. Subscribe here to react to interaction
        /// start/end for a specific interactable type.
        /// </summary>
        public InteractionStream<T> Stream<T>() where T : class, IInteractable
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
            _instant = new InstantInteractor(_instantProcessors);
            _delayed = new DelayedInteractor(_delayedProcessors);

            _delayed.Completed += HandleDelayedCompleted;

            _machine = new InteractionStateMachine(new InteractionContext(
                _resolver,
                _instant,
                _delayed,
                this,
                _events,
                config.HoldThreshold));

            _gameInput.OnInteractStart += _machine.SendStart;
            _gameInput.OnInteractStop += _machine.SendStop;
            _timeManager.OnTick += HandleOnTick;
        }

        public override void OnStopClient()
        {
            _machine?.End();
            Unsubscribe();
        }

        public override void OnStopServer()
        {
            if (_delayed != null)
            {
                _delayed.Completed -= HandleDelayedCompleted;
                _delayed.Dispose();
            }

            _events?.Dispose();
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (_gameInput != null)
            {
                _gameInput.OnInteractStart -= _machine.SendStart;
                _gameInput.OnInteractStop -= _machine.SendStop;
            }

            if (_timeManager != null)
                _timeManager.OnTick -= HandleOnTick;
        }

        private void HandleOnTick()
        {
            if (IsOwner)
                _machine.Tick((float)_timeManager.TickDelta);

            if (IsServerStarted)
                ValidateTarget();
        }

        #region Client

        void IInteractionTransport.SendInstant(Vector3 direction)
        {
            InstantInteractionRPC(direction);
        }

        void IInteractionTransport.SendStartDelayed(Vector3 direction)
        {
            StartDelayedInteractionRPC(direction);
        }

        void IInteractionTransport.SendStop()
        {
            StopInteractionRPC();
        }

        void IInteractionTransport.SendDirection(Vector3 direction)
        {
            UpdateDirectionRPC(direction);
        }

        [TargetRpc]
        private void TargetInteractionStartRPC(NetworkConnection _)
        {
            _machine.NotifyStarted();
        }

        [TargetRpc]
        private void TargetInteractionEndRPC(NetworkConnection _)
        {
            _machine.End();
        }

        #endregion

        #region Server

        /// <summary>
        /// The delayed target finished on its own: stop tracking it and tell the
        /// owner to go back to idle. Stopping it again would reset the progress
        /// it just completed, which is why the session is already closed here.
        /// </summary>
        private void HandleDelayedCompleted() => NotifyInteractionEnd();

        [ServerRpc]
        private void InstantInteractionRPC(Vector3 direction)
        {
            if (TryResolveTarget(direction, out var target))
                _instant.Process(target);
        }

        [ServerRpc]
        private void StartDelayedInteractionRPC(Vector3 direction)
        {
            ReleaseTarget();

            if (!TryResolveTarget(direction, out var target))
            {
                NotifyInteractionEnd();
                return;
            }

            if (!_delayed.TryBegin(target, direction.normalized))
            {
                NotifyInteractionEnd();
                return;
            }

            TargetInteractionStartRPC(Owner);
        }

        [ServerRpc]
        private void UpdateDirectionRPC(Vector3 direction, Channel _ = Channel.Unreliable)
        {
            if (!TargetResolver.IsValidDirection(direction)) return;

            _delayed.SetDirection(direction.normalized);
        }

        [ServerRpc]
        private void StopInteractionRPC()
        {
            ReleaseTarget();
        }

        private bool TryResolveTarget(Vector3 direction, out IInteractable target)
        {
            target = null;

            if (!TargetResolver.IsValidDirection(direction))
                return false;

            return _resolver.TryResolve(direction.normalized, out target) && target.CanInteract;
        }

        private void ValidateTarget()
        {
            if (!_delayed.HasActive)
                return;

            // A target that stopped being valid is released and the owner told
            // to go idle. A target that completed already dropped the processor's
            // reference, so it never reaches this branch.
            if (!_resolver.TryResolve(_delayed.Direction, out var target) || !_delayed.IsStillValid(target))
                ReleaseTarget(notifyOwner: true);
        }

        private void ReleaseTarget(bool notifyOwner = false)
        {
            if (!_delayed.HasActive) return;

            if (notifyOwner)
                NotifyInteractionEnd();

            _delayed.End();
        }

        private void NotifyInteractionEnd()
        {
            if (Owner.IsValid)
                TargetInteractionEndRPC(Owner);
        }

        #endregion
    }
}
