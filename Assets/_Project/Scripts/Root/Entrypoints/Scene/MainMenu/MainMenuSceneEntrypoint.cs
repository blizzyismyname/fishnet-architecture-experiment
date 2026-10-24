using Infrastructure.Networking;
using Gameplay.Systems;
using Shared.SL;
using UI.Presenter.MainMenu;
using UI.View.MainMenu;
using UnityEngine;

namespace Root
{
    public sealed class MainMenuSceneEntrypoint : SceneEntrypointBase
    {
        [SerializeField] private MainMenuView _view;
        [SerializeField] private MainMenuPresenter _presenter;

        private SceneChanger _sceneChanger;

        protected override void OnBoot(IServiceLocator serviceLocator)
        {
            if (!serviceLocator.TryGetService<ILANNetworkService>(out var networkService))
                return;

            if (!serviceLocator.TryGetService<NetworkManagerHandler>(out var handler))
                return;
            
            _presenter.Initialize(networkService, _view);

            _sceneChanger = new SceneChanger(handler.NetworkManager, networkService);
            serviceLocator.Register(_sceneChanger);
        }
    }
}