using Core;
using Infrastructure.Networking;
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

        protected override void OnAfterBoot(IServiceLocator serviceLocator)
        {
            var networkService = ProjectContext.Instance.ServiceLocator.TryGetService<ILANNetworkService>();

            _presenter.Initialize(networkService, _view, destroyCancellationToken);
        }
    }
}