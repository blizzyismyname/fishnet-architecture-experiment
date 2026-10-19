using Core;
using Shared.SL;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Root
{
    public abstract class SceneEntrypointBase : MonoBehaviour
    {
        [SerializeReference] private IBootstrap[] _bootstraps;
        
        private void Start()
        {
            var serviceLocator = InstantiateSceneContext();
            RegisterServices(serviceLocator);
            BootBootstraps(serviceLocator);
            OnAfterBoot(serviceLocator);
        }

        protected virtual void RegisterServices(IServiceLocator serviceLocator)
        {
            
        }
        
        protected virtual void OnAfterBoot(IServiceLocator serviceLocator)
        {
            
        }

        private void BootBootstraps(IServiceLocator serviceLocator)
        {
            foreach (var bootstrap in _bootstraps)
                bootstrap.Boot(serviceLocator);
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