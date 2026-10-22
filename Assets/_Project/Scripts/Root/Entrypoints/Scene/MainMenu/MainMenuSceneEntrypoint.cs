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
            serviceLocator.TryGetService<ILANNetworkService>(out var networkService);

            _presenter.Initialize(networkService, _view, destroyCancellationToken);

            if (serviceLocator.TryGetService<NetworkManagerHandler>(out var networkManagerHandler))
            {
                _sceneChanger = new SceneChanger();
                _sceneChanger.Construct(networkManagerHandler.NetworkManager);
                serviceLocator.Register(_sceneChanger);
            }
        }

        private void OnDestroy()
        {
            _sceneChanger?.Dispose();
        }
    }
}