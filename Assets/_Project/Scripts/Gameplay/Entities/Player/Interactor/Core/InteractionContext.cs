using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Session the interaction states operate on: holds the resolved target, the
    /// aim direction and the hold timer, and wraps the network calls they need.
    /// </summary>
    public sealed class InteractionContext
    {
        private const float DIRECTION_SYNC_ANGLE = 1f;

        private readonly TargetResolver _resolver;
        private readonly InstantInteractor _instant;
        private readonly DelayedInteractor _delayed;
        private readonly IInteractionTransport _transport;
        private readonly InteractionEvents _events;
        private readonly float _holdThreshold;

        public InteractionContext(
            TargetResolver resolver,
            InstantInteractor instant,
            DelayedInteractor delayed,
            IInteractionTransport transport,
            InteractionEvents events,
            float holdThreshold)
        {
            _resolver = resolver;
            _instant = instant;
            _delayed = delayed;
            _transport = transport;
            _events = events;
            _holdThreshold = holdThreshold;
        }

        public float DeltaTime { get; set; }

        /// <summary>
        /// True from the press that resolved a target until the server ends the
        /// session, which also covers an instant interaction still in flight.
        /// </summary>
        public bool IsActive { get; private set; }

        public InteractionKind Kind { get; private set; }
        public IInteractable Target { get; private set; }
        public Vector3 Direction { get; private set; }
        public float HoldElapsed { get; private set; }
        public bool HasHoldThresholdElapsed => HoldElapsed >= _holdThreshold;

        private bool IsStarted { get; set; }

        /// <summary>
        /// Resolves what the press is aimed at and classifies it. Returns false
        /// when nothing can be interacted with, leaving the session inactive.
        /// </summary>
        public bool TryAcquireTarget()
        {
            Vector3 direction = _resolver.LookDirection;
            if (!TargetResolver.IsValidDirection(direction)) return false;
            if (!_resolver.TryResolve(direction, out var target) || !target.CanInteract) return false;

            InteractionKind kind = Classify(target);
            if (kind == InteractionKind.None)
            {
                Debug.LogWarning($"[InteractionContext] No processor claims target: {target}");
                return false;
            }

            Kind = kind;
            Target = target;
            Direction = direction;
            HoldElapsed = 0f;
            return true;
        }

        /// <summary>
        /// Re-resolves the aim right before a deferred dispatch and rejects it
        /// when it drifted off the target the press started on.
        /// </summary>
        public bool TryRefreshDirection()
        {
            Vector3 direction = _resolver.LookDirection;
            if (!TargetResolver.IsValidDirection(direction)) return false;
            if (!_resolver.TryResolve(direction, out var target) || target != Target) return false;

            Direction = direction;
            return true;
        }

        public void TrackHold(float deltaTime) => HoldElapsed += deltaTime;

        public void DispatchInstant()
        {
            _transport.SendInstant(Direction);
            _events.PublishStarted(Target);
            _events.PublishEnded(Target);
        }

        public void DispatchStartDelayed()
        {
            _transport.SendStartDelayed(Direction);
            IsActive = true;
        }

        public void DispatchStop() => _transport.SendStop();

        public void SyncDirection()
        {
            Vector3 direction = _resolver.LookDirection;
            if (!TargetResolver.IsValidDirection(direction)) return;
            if (Vector3.Angle(direction, Direction) < DIRECTION_SYNC_ANGLE) return;

            Direction = direction;
            _transport.SendDirection(direction);
        }

        public void NotifyStarted()
        {
            if (!IsActive) return;

            IsStarted = true;
            _events.PublishStarted(Target);
        }

        public void End()
        {
            if (!IsActive) return;

            bool wasStarted = IsStarted;
            IInteractable target = Target;
            Reset();

            if (wasStarted)
                _events.PublishEnded(target);
        }

        private void Reset()
        {
            IsActive = false;
            IsStarted = false;
            Kind = InteractionKind.None;
            Target = null;
            Direction = Vector3.zero;
            HoldElapsed = 0f;
        }

        private InteractionKind Classify(IInteractable target)
        {
            bool instant = _instant.CanProcess(target);
            bool delayed = _delayed.CanProcess(target);

            if (instant && delayed) return InteractionKind.Both;
            if (delayed) return InteractionKind.Delayed;
            if (instant) return InteractionKind.Instant;

            return InteractionKind.None;
        }
    }
}
