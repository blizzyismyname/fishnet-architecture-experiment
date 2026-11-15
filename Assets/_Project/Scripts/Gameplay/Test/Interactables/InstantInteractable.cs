using FishNet.Object;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay
{
    public class InstantInteractable : NetworkBehaviour, IInstantInteractable
    {
        [SerializeField] private bool _canInteract = true;

        public bool CanInteract => IsServerStarted && _canInteract;

        public void Interact()
        {
            if (!IsServerStarted) return;

            Debug.Log($"[InstantInteractable] Interaction performed with object: {gameObject.name}");
        }
    }
}