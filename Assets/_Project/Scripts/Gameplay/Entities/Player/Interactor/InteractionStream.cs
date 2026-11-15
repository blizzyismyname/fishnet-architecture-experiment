using System.Collections.Generic;
using Gameplay.Shared;
using R3;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Public, typed event source for a single interaction kind. Presentation
    /// layers subscribe to <see cref="Started"/> and <see cref="Ended"/> to drive
    /// visuals such as progress bars or highlights.
    /// </summary>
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

        public void Dispose()
        {
            _started.Dispose();
            _ended.Dispose();
        }
    }

    /// <summary>
    /// Owns the interaction streams and republishes started/ended events to them.
    /// Kept separate from <see cref="Interactor"/> so the network boundary stays
    /// free of presentation concerns.
    /// </summary>
    public sealed class InteractionEvents : System.IDisposable
    {
        private readonly List<IInteractionStream> _streams = new();

        /// <summary>
        /// Returns the stream for <typeparamref name="T"/>, creating it on first use.
        /// Call once during setup so the stream exists before interactions can fire.
        /// </summary>
        public InteractionStream<T> GetStream<T>() where T : class, IInteractable
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                if (_streams[i] is InteractionStream<T> existing)
                    return existing;
            }

            var created = new InteractionStream<T>();
            _streams.Add(created);
            return created;
        }

        public void PublishStarted(IInteractable target)
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                IInteractionStream stream = _streams[i];
                if (stream.Accepts(target))
                    stream.PublishStarted(target);
            }
        }

        public void PublishEnded(IInteractable target)
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                IInteractionStream stream = _streams[i];
                if (stream.Accepts(target))
                    stream.PublishEnded();
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                if (_streams[i] is System.IDisposable disposable)
                    disposable.Dispose();
            }

            _streams.Clear();
        }
    }
}
