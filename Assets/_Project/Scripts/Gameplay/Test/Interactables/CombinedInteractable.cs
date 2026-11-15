using Gameplay.Shared;
using UnityEngine;

namespace Gameplay
{
    /// <summary>
    /// Target that offers both interaction kinds. A tap runs <see cref="Interact"/>,
    /// holding past the interactor's threshold runs <see cref="StartInteraction"/>.
    /// </summary>
    public class CombinedInteractable : DelayedInteractableBase, IInstantInteractable
    {
        public void Interact()
        {
            if (!IsServerStarted) return;

            Debug.Log($"[CombinedInteractable] Instant interaction with object: {gameObject.name}");
        }
        
        private void Start()
        {
            OnInteractionComplete += () => Debug.Log($"[DelayedInteractable] Completed interaction with: {gameObject.name}");
        }
    }
}
