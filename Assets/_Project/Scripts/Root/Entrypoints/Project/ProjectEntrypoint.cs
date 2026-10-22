using Core;
using Infrastructure.Networking.Pooling;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public class ProjectEntrypoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var serviceLocator = SetupServiceLocator();
            
            var networkObjectPool = SetupNetworking(serviceLocator);
            SetupInput(serviceLocator);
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

        private static void SetupInput(IServiceLocator serviceLocator)
        {
            var inputBootstrap = new InputBootstrap();
            inputBootstrap.Boot(serviceLocator);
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