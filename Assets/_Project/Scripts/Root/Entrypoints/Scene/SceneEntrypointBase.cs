using Core;
using Shared.SL;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Root
{
    public abstract class SceneEntrypointBase : MonoBehaviour
    {
        private void Start()
        {
            var serviceLocator = InstantiateSceneContext();
            RegisterServices(serviceLocator);
            OnBoot(serviceLocator);
        }

        protected virtual void RegisterServices(IServiceLocator serviceLocator)
        {
            
        }
        
        protected virtual void OnBoot(IServiceLocator serviceLocator)
        {
            
        }

        private IServiceLocator InstantiateSceneContext()
        {
            var sceneContext = ProjectContext.Instance.CreateMonoChild();
            
            var go = sceneContext.gameObject;
            go.name = "SceneContext";
            SceneManager.MoveGameObjectToScene(go, gameObject.scene);

            return sceneContext.ServiceLocator;
        }
    }
}