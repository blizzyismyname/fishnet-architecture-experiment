using Gameplay.Systems;
using Infrastructure.Networking;
using Infrastructure.SceneManagement;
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
        [SerializeField] private HostStartHandler _hostStartHandler;

        protected override void OnBoot(IServiceLocator serviceLocator)
        {
            if (!serviceLocator.TryGetService<ILANNetworkService>(out var networkService))
            {
                Debug.LogError($"[{nameof(MainMenuSceneEntrypoint)}] {nameof(ILANNetworkService)} is not registered");
                return;
            }

            if (!serviceLocator.TryGetService<SceneChanger>(out var sceneChanger))
            {
                Debug.LogError($"[{nameof(MainMenuSceneEntrypoint)}] {nameof(SceneChanger)} is not registered");
                return;
            }

            _presenter.Initialize(networkService, _view);
            _hostStartHandler.Construct(sceneChanger, networkService);
        }
    }
}