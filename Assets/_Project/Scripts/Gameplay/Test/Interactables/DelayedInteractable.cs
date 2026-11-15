using Gameplay.Shared;
using UnityEngine;

namespace Gameplay
{
    public class DelayedInteractable : DelayedInteractableBase
    {
        private void Start()
        {
            OnInteractionComplete += () => Debug.Log($"[DelayedInteractable] Completed interaction with: {gameObject.name}");
        }
    }
}
