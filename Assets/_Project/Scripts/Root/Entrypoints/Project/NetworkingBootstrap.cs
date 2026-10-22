using FishNet.Managing;
using Infrastructure.Networking;
using Infrastructure.Networking.Pooling;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public class NetworkingBootstrap
    {
        private const string NetworkManagerResourcePath = "Networking/NetworkManager";

        public NetworkObjectPool Boot(IServiceLocator serviceLocator)
        {
            var networkManagerPrefab = Resources.Load<NetworkManager>(NetworkManagerResourcePath);
            if (networkManagerPrefab == null)
            {
                Debug.LogError($"[NetworkingBootstrap] Failed to load NetworkManager prefab from Resources path: {NetworkManagerResourcePath}");
                throw new System.InvalidOperationException($"NetworkManager prefab not found at path: {NetworkManagerResourcePath}");
            }

            var networkManagerInstance = Object.Instantiate(networkManagerPrefab);
            Object.DontDestroyOnLoad(networkManagerInstance.gameObject);
            
            if (!networkManagerInstance.TryGetComponent<NetworkObjectPool>(out var networkObjectPool))
            {
                Debug.LogError($"[NetworkingBootstrap] NetworkObjectPool component not found on NetworkManager instance.");
                throw new System.InvalidOperationException("NetworkObjectPool component is missing.");
            }
            
            var networkManagerHandler = new NetworkManagerHandler(networkManagerInstance);
            serviceLocator.Register(networkManagerHandler);

            var networkService = new NetworkService(networkManagerInstance);

            serviceLocator.Register<INetworkService>(networkService);
            serviceLocator.Register<ILANNetworkService>(networkService);
            serviceLocator.Register<ISteamNetworkService>(networkService);
            
            return networkObjectPool;
        }
    }
}