using System;
using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    [Serializable]
    public abstract class InteractionProcessor<T> : IInteractionProcessor where T : class, IInteractable
    {
        public abstract bool MatchesTarget(IInteractable interactable);

        public bool CanProcess(IInteractable interactable) => interactable is T;

        public bool Process(IInteractable interactable) => interactable is T typed && OnProcess(typed);

        public void StopProcess() => OnStop();

        public void Dispose() => OnStop();

        protected abstract bool OnProcess(T interactable);

        protected abstract void OnStop();
    }
}