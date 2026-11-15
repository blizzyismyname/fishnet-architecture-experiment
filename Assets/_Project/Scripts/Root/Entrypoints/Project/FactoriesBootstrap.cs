using System;
using Infrastructure;
using Infrastructure.Networking;
using Infrastructure.Networking.Pooling;
using Root.Configs;
using Root.Factories;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public class FactoriesBootstrap
    {
        private const string ASSET_REGISTRY_PATH = "Configs/AssetRegistry";

        public void Boot(IServiceLocator serviceLocator, NetworkObjectPool networkObjectPool)
        {
            var assetRegistry = Resources.Load<AssetRegistry>(ASSET_REGISTRY_PATH);
            if (assetRegistry == null)
            {
                Debug.LogError($"[FactoriesBootstrap] Failed to load AssetRegistry from Resources path: {ASSET_REGISTRY_PATH}");
                throw new InvalidOperationException($"AssetRegistry not found at path: {ASSET_REGISTRY_PATH}");
            }

            var playerPrefab = assetRegistry.PlayerPrefab;
            if (playerPrefab == null)
            {
                Debug.LogError("[FactoriesBootstrap] PlayerPrefab is missing in AssetRegistry.");
                throw new InvalidOperationException("PlayerPrefab is missing in AssetRegistry.");
            }

            var playerConfig = assetRegistry.PlayerConfig;
            if (playerConfig == null)
            {
                Debug.LogError("[FactoriesBootstrap] PlayerConfig is missing in AssetRegistry.");
                throw new InvalidOperationException("PlayerConfig is missing in AssetRegistry.");
            }

            var cameraConfig = assetRegistry.CameraConfig;
            if (cameraConfig == null)
            {
                Debug.LogError("[FactoriesBootstrap] CameraConfig is missing in AssetRegistry.");
                throw new InvalidOperationException("CameraConfig is missing in AssetRegistry.");
            }

            var interactorConfig = assetRegistry.InteractorConfig;
            if (interactorConfig == null)
            {
                Debug.LogError("[FactoriesBootstrap] InteractorConfig is missing in AssetRegistry.");
                throw new InvalidOperationException("InteractorConfig is missing in AssetRegistry.");
            }

            var gameInput = serviceLocator.GetService<GameInput>();
            var networkManager = serviceLocator.GetService<NetworkManagerHandler>().NetworkManager;

            var timeManager = networkManager.TimeManager;
            
            var playerFactory = new PlayerFactory(playerPrefab, playerConfig, cameraConfig, interactorConfig, gameInput, timeManager);
            networkObjectPool.RegisterFactory(playerPrefab, playerFactory);

            Debug.Log("[FactoriesBootstrap] PlayerFactory successfully registered.");
        }
    }
}