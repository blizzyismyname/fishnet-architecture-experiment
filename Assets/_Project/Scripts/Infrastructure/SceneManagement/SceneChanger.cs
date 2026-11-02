using System;
using FishNet.Managing.Scened;
using Shared.SL;

namespace Infrastructure.SceneManagement
{
    public class SceneChanger : IService
    {
        private readonly SceneManager _sceneManager;

        private string _currentScene;

        public event Action<string> OnSceneLoadEnd;

        public SceneChanger(SceneManager sceneManager)
        {
            _sceneManager = sceneManager;
            _sceneManager.OnLoadEnd += HandleLoadEnd;
        }

        public void LoadScene(string sceneName)
        {
            SceneLoadData loadData = new(sceneName)
            {
                ReplaceScenes = ReplaceOption.All
            };
            _sceneManager.LoadGlobalScenes(loadData);
            _currentScene = sceneName;
        }

        private void HandleLoadEnd(SceneLoadEndEventArgs args)
        {
            OnSceneLoadEnd?.Invoke(_currentScene);
        }
    }
}