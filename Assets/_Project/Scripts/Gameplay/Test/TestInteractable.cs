using FishNet.Object;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay
{
    public class TestInteractable : NetworkBehaviour, IInteractable
    {
        [field: SerializeField] public bool CanInteract { get; set; } = true;
        [field: SerializeField] public bool HasProgress { get; set; } = false;
        [field: SerializeField] public float InteractionDuration { get; set; } = 2f;

        public float InteractionProgress { get; private set; }

        public void StartInteraction()
        {
            if (!IsServerStarted) return;

            Debug.Log($"[TestInteractable] Interaction started with object: {gameObject.name} (Server)");
            InteractionProgress = 0f;
        }

        public void StopInteraction()
        {
            if (!IsServerStarted) return;

            Debug.Log($"[TestInteractable] Interaction stopped with object: {gameObject.name} (Server)");
            InteractionProgress = 0f;
        }
    }
}