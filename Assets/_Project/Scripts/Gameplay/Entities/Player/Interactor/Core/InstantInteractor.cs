using System.Collections.Generic;
using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Runs the instant processors. Nothing outlives <see cref="Process"/>, so
    /// this type holds no session state and needs no shutdown.
    /// </summary>
    public sealed class InstantInteractor
    {
        private readonly IReadOnlyList<IInstantInteractionProcessor> _processors;

        public InstantInteractor(IReadOnlyList<IInstantInteractionProcessor> processors)
        {
            _processors = processors;
        }

        public bool CanProcess(IInteractable target)
        {
            return TryGetProcessor(target, out _);
        }

        public bool Process(IInteractable target)
        {
            return TryGetProcessor(target, out var processor) && processor.Process(target);
        }

        private bool TryGetProcessor(IInteractable target, out IInstantInteractionProcessor processor)
        {
            for (int i = 0; i < _processors.Count; i++)
            {
                IInstantInteractionProcessor candidate = _processors[i];
                if (candidate == null || !candidate.CanProcess(target)) continue;

                processor = candidate;
                return true;
            }

            processor = null;
            return false;
        }
    }
}