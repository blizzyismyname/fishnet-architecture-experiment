using System;
using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Networking;
using Shared.SL;
using UI.View.MainMenu;
using Utils;

namespace UI.Presenter.MainMenu
{
    public sealed class MainMenuPresenter : IService, IDisposable
    {
        private readonly ILANNetworkService _networkService;
        private readonly MainMenuView _view;
        private readonly CancellationTokenSource _cts;
        private bool _disposed;

        public MainMenuPresenter(ILANNetworkService networkService, MainMenuView view)
        {
            _networkService = networkService ?? throw new ArgumentNullException(nameof(networkService));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _cts = new CancellationTokenSource();

            _view.OnHostRequested += HandleHostRequested;
            _view.OnConnectRequested += HandleConnectRequested;
        }

        private void HandleHostRequested(string ip, string port)
        {
            if (_disposed) return;
            ExecuteHostAsync(port).Forget();
        }

        private void HandleConnectRequested(string ip, string port)
        {
            if (_disposed) return;
            ExecuteConnectAsync(ip, port).Forget();
        }

        private async UniTask ExecuteHostAsync(string portString)
        {
            _view.SetInteractable(false);
            _view.UpdateStatus("Настройка хоста...");

            if (!ushort.TryParse(portString, out var port))
            {
                _view.UpdateStatus("Ошибка: Неверный формат порта");
                _view.SetInteractable(true);
                return;
            }

            _networkService.SetPort(port);
            _view.UpdateStatus("Инициализация хоста...");

            var result = await _networkService.StartHostAsync(_cts.Token);
            HandleResult(result, "Хост запущен");
        }

        private async UniTask ExecuteConnectAsync(string ipString, string portString)
        {
            _view.SetInteractable(false);
            _view.UpdateStatus("Настройка подключения...");

            if (!IPAddress.TryParse(ipString, out var ipAddress))
            {
                _view.UpdateStatus("Ошибка: Неверный формат IP");
                _view.SetInteractable(true);
                return;
            }

            if (!ushort.TryParse(portString, out var port))
            {
                _view.UpdateStatus("Ошибка: Неверный формат порта");
                _view.SetInteractable(true);
                return;
            }

            var addressResult = _networkService.SetAddress(ipAddress);
            if (addressResult.IsError)
            {
                _view.UpdateStatus($"Ошибка: {addressResult.Message}");
                _view.SetInteractable(true);
                return;
            }

            _networkService.SetPort(port);
            _view.UpdateStatus("Подключение к серверу...");

            var connectResult = await _networkService.StartLANClientAsync(_cts.Token);
            HandleResult(connectResult, "Успешное подключение");
        }

        private void HandleResult(Result result, string successMessage)
        {
            if (_disposed) return;

            if (result.IsSuccess)
            {
                _view.UpdateStatus(successMessage);
            }
            else
            {
                _view.UpdateStatus($"Ошибка: {result.Message}");
                _view.SetInteractable(true);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _view.OnHostRequested -= HandleHostRequested;
            _view.OnConnectRequested -= HandleConnectRequested;

            if (!_cts.IsCancellationRequested)
            {
                _cts.Cancel();
            }
            _cts.Dispose();
        }
    }
}