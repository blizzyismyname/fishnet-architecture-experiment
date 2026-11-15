using System;
using System.Collections.Generic;
using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Owns processor selection and the active interaction's lifetime.
    /// Producers are supplied by the caller because they are serialized on the
    /// NetworkBehaviour; this type only drives them.
    /// </summary>
    public sealed class InteractionDispatcher : IDisposable
    {
        private readonly IReadOnlyList<IInteractionProcessor> _processors;

        public InteractionDispatcher(IReadOnlyList<IInteractionProcessor> processors)
        {
            _processors = processors;
        }

        public bool HasActive => Active != null;

        private IInteractionProcessor Active { get; set; }

        public void Dispose()
        {
            End();

            for (int i = 0; i < _processors.Count; i++)
                _processors[i]?.Dispose();
        }

        /// <summary>
        /// True when some processor is willing to handle the target. Lets the
        /// client skip sending an RPC the server would only reject.
        /// </summary>
        public bool CanProcess(IInteractable target)
        {
            return TryGetProcessor(target, out _);
        }

        /// <summary>
        /// Selects a processor for the target and starts it.
        /// Returns false when no processor claims the target or it refuses to start.
        /// </summary>
        public bool TryBegin(IInteractable target)
        {
            if (!TryGetProcessor(target, out var processor))
            {
                string targetName = target is UnityEngine.Component component ? component.name : "unknown";
                UnityEngine.Debug.LogWarning($"No interaction processor found for target: {targetName}");
                return false;
            }

            if (!processor.Process(target))
                return false;

            Active = processor;
            return true;
        }

        /// <summary>
        /// True while the active processor still claims the target. A processor
        /// that reports false is released on the next validation tick.
        /// </summary>
        public bool IsStillValid(IInteractable target)
        {
            return Active != null && Active.MatchesTarget(target);
        }

        public void End()
        {
            IInteractionProcessor processor = Active;
            if (processor == null)
                return;

            Active = null;
            processor.StopProcess();
        }

        private bool TryGetProcessor(IInteractable target, out IInteractionProcessor processor)
        {
            foreach (var candidate in _processors)
            {
                if (candidate == null || !candidate.CanProcess(target)) continue;

                processor = candidate;
                return true;
            }

            processor = null;
            return false;
        }
    }
}
