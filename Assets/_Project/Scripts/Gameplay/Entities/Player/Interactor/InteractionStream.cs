using Gameplay.Shared;
using R3;

namespace Gameplay.Entities.Player
{
    public sealed class InteractionStream<T> : IInteractionStream where T : class, IInteractable
    {
        private readonly Subject<T> _started = new();
        private readonly Subject<Unit> _ended = new();

        public Observable<T> Started => _started;
        public Observable<Unit> Ended => _ended;

        public bool Accepts(IInteractable interactable) => interactable is T;

        public void PublishStarted(IInteractable interactable)
        {
            if (interactable is T typed)
                _started.OnNext(typed);
        }

        public void PublishEnded() => _ended.OnNext(Unit.Default);
    }
}