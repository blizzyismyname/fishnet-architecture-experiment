using Core;
using Infrastructure.Networking;
using Infrastructure.Networking.Pooling;
using Infrastructure.SceneManagement;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public static class ProjectEntrypoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var serviceLocator = SetupServiceLocator();

            var networkObjectPool = SetupNetworking(serviceLocator);
            SetupScenes(serviceLocator);
            SetupInput(serviceLocator);
            SetupUi(serviceLocator);
            SetupFactories(serviceLocator, networkObjectPool);

            SetupProjectContext(serviceLocator);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Application.targetFrameRate = 2000;
#endif
        }

        private static IServiceLocator SetupServiceLocator()
        {
            return new ServiceLocatorBootstrap().Boot();
        }

        private static NetworkObjectPool SetupNetworking(IServiceLocator serviceLocator)
        {
            var networkingBootstrap = new NetworkingBootstrap();
            return networkingBootstrap.Boot(serviceLocator);
        }

        private static void SetupScenes(IServiceLocator serviceLocator)
        {
            if (!serviceLocator.TryGetService<NetworkManagerHandler>(out var handler))
            {
                Debug.LogError($"[{nameof(ProjectEntrypoint)}] {nameof(NetworkManagerHandler)} is not registered");
                return;
            }

            serviceLocator.Register(new SceneChanger(handler.NetworkManager.SceneManager));
        }

        private static void SetupInput(IServiceLocator serviceLocator)
        {
            var inputBootstrap = new InputBootstrap();
            inputBootstrap.Boot(serviceLocator);
        }

        private static void SetupUi(IServiceLocator serviceLocator)
        {
            var uiBootstrap = new UiBootstrap();
            uiBootstrap.Boot(serviceLocator);
        }

        private static void SetupFactories(IServiceLocator serviceLocator, NetworkObjectPool networkObjectPool)
        {
            var factoriesBootstrap = new FactoriesBootstrap();
            factoriesBootstrap.Boot(serviceLocator, networkObjectPool);
        }

        private static void SetupProjectContext(IServiceLocator serviceLocator)
        {
            new ProjectContext(serviceLocator);
        }
    }
}