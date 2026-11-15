using System;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    [Serializable]
    public class InstantInteractableProcessor : InteractionProcessor<IInstantInteractable>
    {
        public override bool MatchesTarget(IInteractable interactable) => false;

        protected override bool OnProcess(IInstantInteractable interactable)
        {
            Debug.Log($"[InstantInteractableProcessor] Starting instant interaction");
            interactable.Interact();
            return true;
        }

        protected override void OnStop()
        {
        }
    }
}
