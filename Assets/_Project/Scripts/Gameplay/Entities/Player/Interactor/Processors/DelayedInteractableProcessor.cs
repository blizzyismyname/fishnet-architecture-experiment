using System;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    [Serializable]
    public class DelayedInteractableProcessor : DelayedInteractionProcessorBase<IDelayedInteractable>
    {
        private IDelayedInteractable _interactable;

        public override bool MatchesTarget(IInteractable interactable) => interactable == _interactable;

        protected override bool OnProcess(IDelayedInteractable interactable)
        {
            Debug.Log("[DelayedInteractableProcessor] Starting interaction");
            _interactable = interactable;
            interactable.OnInteractionComplete += HandleInteractionComplete;
            interactable.StartInteraction();
            return true;
        }

        protected override void OnStop()
        {
            IDelayedInteractable interactable = _interactable;
            if (interactable == null)
                return;

            Detach();
            Debug.Log("[DelayedInteractableProcessor] Stopping interaction");
            interactable.StopInteraction();
        }

        /// <summary>
        /// The target finished on its own, so it is only dropped. Stopping it would
        /// reset the progress it just completed.
        /// </summary>
        private void HandleInteractionComplete()
        {
            Detach();
            RaiseCompleted();
        }

        private void Detach()
        {
            if (_interactable != null)
                _interactable.OnInteractionComplete -= HandleInteractionComplete;

            _interactable = null;
        }
    }
}
