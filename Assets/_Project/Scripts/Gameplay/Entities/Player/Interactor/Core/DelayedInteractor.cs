using System;
using System.Collections.Generic;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Runs the delayed processors and owns the resulting session: it stays open
    /// until stopped, until the aim drifts off the target, or until the target
    /// reports completion.
    /// </summary>
    public sealed class DelayedInteractor : IDisposable
    {
        private readonly IReadOnlyList<IDelayedInteractionProcessor> _processors;

        private IDelayedInteractionProcessor _active;
        private Vector3 _direction;

        public DelayedInteractor(IReadOnlyList<IDelayedInteractionProcessor> processors)
        {
            _processors = processors;
        }

        /// <summary>
        /// Raised once the target completed on its own. The session is already
        /// closed when this fires, so the handler only has to inform the owner.
        /// </summary>
        public event Action Completed;

        public bool HasActive => _active != null;

        public Vector3 Direction => _direction;

        public bool CanProcess(IInteractable target) => TryGetProcessor(target, out _);

        public bool TryBegin(IInteractable target, Vector3 direction)
        {
            if (!TryGetProcessor(target, out var processor) || !processor.Process(target))
                return false;

            _active = processor;
            _active.Completed += HandleCompleted;
            _direction = direction;
            return true;
        }

        public void SetDirection(Vector3 direction) => _direction = direction;

        public bool IsStillValid(IInteractable target) => _active != null && _active.MatchesTarget(target);

        public void End()
        {
            IDelayedInteractionProcessor processor = _active;
            if (processor == null)
                return;

            _active = null;
            processor.Completed -= HandleCompleted;
            processor.StopProcess();
        }

        public void Dispose()
        {
            End();

            for (int i = 0; i < _processors.Count; i++)
                (_processors[i] as IDisposable)?.Dispose();
        }

        private void HandleCompleted()
        {
            IDelayedInteractionProcessor processor = _active;
            if (processor == null)
                return;

            _active = null;
            processor.Completed -= HandleCompleted;
            Completed?.Invoke();
        }

        private bool TryGetProcessor(IInteractable target, out IDelayedInteractionProcessor processor)
        {
            for (int i = 0; i < _processors.Count; i++)
            {
                IDelayedInteractionProcessor candidate = _processors[i];
                if (candidate == null || !candidate.CanProcess(target)) continue;

                processor = candidate;
                return true;
            }

            processor = null;
            return false;
        }
    }
}
