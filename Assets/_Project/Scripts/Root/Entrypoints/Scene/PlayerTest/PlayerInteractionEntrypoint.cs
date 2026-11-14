using FishNet.Object;
using Gameplay.Systems;
using Infrastructure.Networking;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public class PlayerInteractionEntrypoint : SceneEntrypointBase
    {
        [SerializeField] private ClientJoinHandler _clientJoinHandler;
        [SerializeField] private NetworkObject _interactablePrefab;
        [SerializeField] private Vector3 _spawnPosition = new (0f, 1f, 3f);

        protected override void OnBoot(IServiceLocator serviceLocator)
        {
            var networkManagerHandler = serviceLocator.GetService<NetworkManagerHandler>();
            _clientJoinHandler.Construct(networkManagerHandler.NetworkManager);

            if (networkManagerHandler.NetworkManager.IsServerStarted && _interactablePrefab != null)
            {
                var instance = Instantiate(_interactablePrefab, _spawnPosition, Quaternion.identity);
                networkManagerHandler.NetworkManager.ServerManager.Spawn(instance);
            }
        }
    }
}