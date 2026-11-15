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
        [SerializeField] private NetworkObject _delayedInteractablePrefab;
        [SerializeField] private NetworkObject _instantInteractablePrefab;
        [SerializeField] private NetworkObject _combinedInteractablePrefab;

        protected override void OnBoot(IServiceLocator serviceLocator)
        {
            var networkManagerHandler = serviceLocator.GetService<NetworkManagerHandler>();
            _clientJoinHandler.Construct(networkManagerHandler.NetworkManager);

            if (networkManagerHandler.NetworkManager.IsServerStarted)
            {
                if (_delayedInteractablePrefab != null)
                {
                    var delayedInstance = Instantiate(_delayedInteractablePrefab, new Vector3(0f, 2f, 3f), Quaternion.identity);
                    networkManagerHandler.NetworkManager.ServerManager.Spawn(delayedInstance);
                }

                if (_instantInteractablePrefab != null)
                {
                    var instantInstance = Instantiate(_instantInteractablePrefab, new Vector3(0f, 3f, 3f), Quaternion.identity);
                    networkManagerHandler.NetworkManager.ServerManager.Spawn(instantInstance);
                }

                if (_combinedInteractablePrefab != null)
                {
                    var combinedInstance = Instantiate(_combinedInteractablePrefab, new Vector3(1f, 2f, 3f), Quaternion.identity);
                    networkManagerHandler.NetworkManager.ServerManager.Spawn(combinedInstance);
                }
            }
        }
    }
}