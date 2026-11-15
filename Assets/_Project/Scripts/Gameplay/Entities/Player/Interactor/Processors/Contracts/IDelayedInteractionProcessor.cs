using System;
using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Interaction with a lifetime: it stays active after
    /// <see cref="IInteractionProcessor.Process"/> until stopped, until the
    /// target no longer matches, or until the target reports completion.
    /// </summary>
    public interface IDelayedInteractionProcessor : IInteractionProcessor, IDisposable
    {
        /// <summary>
        /// Raised when the target finished on its own, so the session can close
        /// without waiting for the next validation tick.
        /// </summary>
        event Action Completed;

        bool MatchesTarget(IInteractable interactable);

        void StopProcess();
    }
}
