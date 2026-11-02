using Infrastructure.Networking;
using Infrastructure.SceneManagement;
using R3;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gameplay.Systems
{
    public class HostStartHandler : MonoBehaviour
    {
#if UNITY_EDITOR
        [SerializeField] private SceneAsset _scene;
#endif
        [SerializeField, HideInInspector] private string _sceneName;

        private DisposableBag _disposables;
        private SceneChanger _sceneChanger;

        public void Construct(SceneChanger sceneChanger, INetworkService networkService)
        {
            _sceneChanger = sceneChanger;

            networkService.OnHostStart.Subscribe(HandleHostStart).AddTo(ref _disposables);
        }

        private void OnDestroy()
        {
            _disposables.Dispose();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _sceneName = _scene != null ? _scene.name : string.Empty;
        }
#endif

        private void HandleHostStart(Unit _)
        {
            _sceneChanger.LoadScene(_sceneName);

            Debug.Log($"[HostStartHandler] Loading scene: {_sceneName}");
        }
    }
}