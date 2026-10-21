using Infrastructure.Networking;
using Shared.SL;
using UI.Presenter.MainMenu;
using UI.View.MainMenu;

namespace Root
{
    public sealed class MainMenuBootstrap : IBootstrap
    {
        private MainMenuView _view;

        public void SetView(MainMenuView view)
        {
            _view = view;
        }

        public void Boot(IServiceLocator serviceLocator)
        {
            var networkService = serviceLocator.TryGetService<ILANNetworkService>();
            var presenter = new MainMenuPresenter(networkService, _view);
            serviceLocator.Register(presenter);
        }
    }
}