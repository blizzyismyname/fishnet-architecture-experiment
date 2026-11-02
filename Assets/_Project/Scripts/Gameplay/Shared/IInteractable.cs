namespace Gameplay.Shared
{
    /// <summary>
    /// Represents an object that can be interacted with.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Gets the current interaction progress, ranging from 0 to 1.
        /// </summary>
        float InteractionProgress { get; }

        float InteractionDuration { get; }

        bool HasProgress { get; }

        bool CanInteract { get; }

        /// <summary>
        /// Starts the interaction with this object.
        /// </summary>
        void StartInteraction();

        /// <summary>
        /// Stops the interaction with this object.
        /// </summary>
        void StopInteraction();
    }
}