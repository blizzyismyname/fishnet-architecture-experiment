using System;
using Gameplay.Shared;

namespace Gameplay.Entities.Player
{
    public interface IInteractionProcessor : IDisposable
    {
        bool CanProcess(IInteractable interactable);
        bool Process(IInteractable interactable);
        void StopProcess();
    }
}