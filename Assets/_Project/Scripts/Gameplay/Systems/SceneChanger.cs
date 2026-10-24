using System;
using FishNet.Managing;
using FishNet.Managing.Scened;
using Infrastructure.Networking;
using R3;
using Shared.SL;
using UnityEngine;

namespace Gameplay.Systems
{
    public class SceneChanger : IDisposable, IService
    {
        private DisposableBag _disposables;
        private bool _isDisposed;
        
        private readonly NetworkManager _networkManager;
        private readonly INetworkService _networkService;
        private const string GameplaySceneName = "PlayerMovement_Test";

        public SceneChanger(NetworkManager networkManager, INetworkService networkService)
        {
            _networkManager = networkManager;
            _networkService = networkService;

            _networkService.OnHostStart.Subscribe(HandleHostStart).AddTo(ref _disposables);
        }

        private void HandleHostStart(Unit _)
        {
            if (_isDisposed) return;
            LoadGameplayScene();
        }
        
        private void LoadGameplayScene()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(SceneChanger));

            SceneLoadData sld = new SceneLoadData(GameplaySceneName)
            {
                ReplaceScenes = ReplaceOption.All
            };

            _networkManager.SceneManager.LoadGlobalScenes(sld);

            Debug.Log($"[SceneChanger] Loading scene: {GameplaySceneName}");
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            _disposables.Dispose();
        }
    }
}