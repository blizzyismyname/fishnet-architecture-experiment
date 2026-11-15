using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Non-generic handle so the publisher can fan out across streams without
    /// knowing their target types.
    /// </summary>
    public interface IInteractionStream
    {
        bool Accepts(IInteractable interactable);
        void PublishStarted(IInteractable interactable);
        void PublishEnded();
    }
}
