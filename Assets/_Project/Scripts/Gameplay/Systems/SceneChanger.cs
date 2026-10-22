using System;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting;
using Shared.SL;
using UnityEngine;

namespace Gameplay.Systems
{
    public class SceneChanger : IDisposable, IService
    {
        private NetworkManager _networkManager;
        private const string GameplaySceneName = "PlayerMovement_Test";

        public void Construct(NetworkManager networkManager)
        {
            _networkManager = networkManager;

            _networkManager.ServerManager.OnServerConnectionState += ServerManager_OnServerConnectionState;
        }

        private void ServerManager_OnServerConnectionState(ServerConnectionStateArgs args)
        {
            if (args.ConnectionState == LocalConnectionState.Started)
            {
                LoadGameplayScene();
            }
        }

        private void LoadGameplayScene()
        {
            SceneLoadData sld = new SceneLoadData(GameplaySceneName)
            {
                ReplaceScenes = ReplaceOption.All
            };

            _networkManager.SceneManager.LoadGlobalScenes(sld);

            Debug.Log($"[SceneChanger] Сервер запущен. Загрузка сцены: {GameplaySceneName}");
        }

        public void Dispose()
        {
            if (_networkManager != null && _networkManager.ServerManager != null)
            {
                _networkManager.ServerManager.OnServerConnectionState -= ServerManager_OnServerConnectionState;
            }
        }
    }
}