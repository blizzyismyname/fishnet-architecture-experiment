using Shared.SL;
using UI.View.MainMenu;
using UnityEngine;

namespace Root
{
    public sealed class MainMenuSceneEntrypoint : SceneEntrypointBase
    {
        [SerializeField] private MainMenuView _view;

        protected override void OnAfterBoot(IServiceLocator serviceLocator)
        {
            var bootstrap = new MainMenuBootstrap();
            bootstrap.SetView(_view);
            bootstrap.Boot(serviceLocator);
        }
    }
}