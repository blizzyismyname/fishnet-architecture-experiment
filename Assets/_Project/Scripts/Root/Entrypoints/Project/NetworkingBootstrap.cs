using FishNet.Managing;
using Infrastructure.Networking;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public class NetworkingBootstrap
    {
        private const string NetworkManagerResourcePath = "Networking/NetworkManager";

        public void Boot(IServiceLocator serviceLocator)
        {
            var networkManagerPrefab = Resources.Load<NetworkManager>(NetworkManagerResourcePath);
            if (networkManagerPrefab == null)
            {
                Debug.LogError($"[NetworkingBootstrap] Failed to load NetworkManager prefab from Resources path: {NetworkManagerResourcePath}");
                return;
            }

            var networkManagerInstance = Object.Instantiate(networkManagerPrefab);
            Object.DontDestroyOnLoad(networkManagerInstance.gameObject);
            
            var networkManagerHandler = new NetworkManagerHandler(networkManagerInstance);
            serviceLocator.Register(networkManagerHandler);

            var networkService = new NetworkService(networkManagerInstance);

            serviceLocator.Register<INetworkService>(networkService);
            serviceLocator.Register<ILANNetworkService>(networkService);
            serviceLocator.Register<ISteamNetworkService>(networkService);
        }
    }
}