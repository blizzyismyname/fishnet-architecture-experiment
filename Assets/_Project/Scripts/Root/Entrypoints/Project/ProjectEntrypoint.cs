using Core;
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
            
            SetupNetworking(serviceLocator);
            SetupInput(serviceLocator);
            
            SetupProjectContext(serviceLocator);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Application.targetFrameRate = 2000;
#endif
        }

        private static IServiceLocator SetupServiceLocator()
        {
            return new ServiceLocatorBootstrap().Boot();
        }

        private static void SetupNetworking(IServiceLocator serviceLocator)
        {
            var networkingBootstrap = new NetworkingBootstrap();
            networkingBootstrap.Boot(serviceLocator);
        private static void SetupInput(IServiceLocator serviceLocator)
        {
            var inputBootstrap = new InputBootstrap();
            inputBootstrap.Boot(serviceLocator);
        }
        }

        private static void SetupProjectContext(IServiceLocator serviceLocator)
        {
            new ProjectContext(serviceLocator);
        }
    }
}