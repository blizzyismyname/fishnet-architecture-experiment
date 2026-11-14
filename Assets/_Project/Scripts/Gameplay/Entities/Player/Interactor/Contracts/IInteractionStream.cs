using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    public interface IInteractionStream
    {
        bool Accepts(IInteractable interactable);
        void PublishStarted(IInteractable interactable);
        void PublishEnded();
    }
}