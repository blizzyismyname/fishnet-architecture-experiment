using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Common part of every processor: it claims a target and handles it once.
    /// How long handling lasts is defined by <see cref="IInstantInteractionProcessor"/>
    /// and <see cref="IDelayedInteractionProcessor"/>.
    /// </summary>
    public interface IInteractionProcessor
    {
        bool CanProcess(IInteractable interactable);

        /// <summary>
        /// Starts handling the target. Returning false reports the target as
        /// unhandled, which aborts the interaction.
        /// </summary>
        bool Process(IInteractable interactable);
    }
}