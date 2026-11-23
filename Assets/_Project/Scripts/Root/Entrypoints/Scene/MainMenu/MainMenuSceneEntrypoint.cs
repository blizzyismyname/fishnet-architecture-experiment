using Gameplay.Systems;
using Infrastructure.Networking;
using Infrastructure.SceneManagement;
using Shared.SL;
using Shared.UI;
using UI.Presenter.MainMenu;
using UI.View.MainMenu;
using UnityEngine;

namespace Root
{
    public sealed class MainMenuSceneEntrypoint : SceneEntrypointBase
    {
        private const string MainMenuScopeId = "main-menu";

        [SerializeField] private MainMenuView _view;
        [SerializeField] private MainMenuPresenter _presenter;
        [SerializeField] private HostStartHandler _hostStartHandler;

        private IUiRootScope _uiRoot;
        private IUiScopeHierarchy _uiHierarchy;
        private IUiScope _scope;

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

            if (!serviceLocator.TryGetService<IUiRootScope>(out _uiRoot))
            {
                Debug.LogError($"[{nameof(MainMenuSceneEntrypoint)}] {nameof(IUiRootScope)} is not registered");
                return;
            }

            if (!serviceLocator.TryGetService<IUiScopeHierarchy>(out _uiHierarchy))
            {
                Debug.LogError($"[{nameof(MainMenuSceneEntrypoint)}] {nameof(IUiScopeHierarchy)} is not registered");
                return;
            }

            _scope = _uiRoot.CreateScope(MainMenuScopeId);
            _view.Construct(_scope);
            _scope.AddWindow(_view);

            _presenter.Initialize(networkService, _view);
            _hostStartHandler.Construct(sceneChanger, networkService);

            _uiHierarchy.EnterScope(_scope);
        }

        private void OnDestroy()
        {
            _uiRoot?.RemoveScope(_scope);
        }
    }
}
