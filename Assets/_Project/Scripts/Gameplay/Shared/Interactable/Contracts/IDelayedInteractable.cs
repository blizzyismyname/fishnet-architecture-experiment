using System;

namespace Gameplay.Shared
{
    public interface IDelayedInteractable : IInteractable
    {
        event Action OnInteractionComplete;
        /// <summary>
        /// Gets the current interaction progress, ranging from 0 to 1.
        /// </summary>
        float InteractionProgress { get; }

        float InteractionDuration { get; }
        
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