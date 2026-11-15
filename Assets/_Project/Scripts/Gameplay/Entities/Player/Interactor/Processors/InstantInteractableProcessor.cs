using System;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    [Serializable]
    public class InstantInteractableProcessor : InstantInteractionProcessorBase<IInstantInteractable>
    {
        protected override bool OnProcess(IInstantInteractable interactable)
        {
            Debug.Log($"[InstantInteractableProcessor] Starting instant interaction");
            interactable.Interact();
            return true;
        }
    }
}
