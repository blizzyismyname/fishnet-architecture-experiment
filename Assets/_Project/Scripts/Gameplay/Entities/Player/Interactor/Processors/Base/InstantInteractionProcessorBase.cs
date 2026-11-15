using System;
using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    [Serializable]
    public abstract class InstantInteractionProcessorBase<T> : IInstantInteractionProcessor where T : class, IInstantInteractable
    {
        public bool CanProcess(IInteractable interactable) => interactable is T;

        public bool Process(IInteractable interactable) => interactable is T typed && OnProcess(typed);

        protected abstract bool OnProcess(T interactable);
    }
}