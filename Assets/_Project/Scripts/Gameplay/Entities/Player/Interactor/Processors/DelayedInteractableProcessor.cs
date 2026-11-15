using System;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    [Serializable]
    public class DelayedInteractableProcessor : InteractionProcessor<IDelayedInteractable>
    {
        private IDelayedInteractable _interactable;

        public override bool MatchesTarget(IInteractable interactable) => interactable == _interactable;

        protected override bool OnProcess(IDelayedInteractable interactable)
        {
            Debug.Log("[DelayedInteractableProcessor] Starting interaction");
            _interactable = interactable;
            interactable.StartInteraction();
            return true;
        }

        protected override void OnStop()
        {
            Debug.Log("[DelayedInteractableProcessor] Stopping interaction");
            _interactable.StopInteraction();
        }
    }
}
