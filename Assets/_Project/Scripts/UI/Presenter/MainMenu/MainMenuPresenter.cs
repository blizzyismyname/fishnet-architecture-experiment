using System;
using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Networking;
using UI.View.MainMenu;
using UnityEngine;
using Utils;

namespace UI.Presenter.MainMenu
{
    public sealed class MainMenuPresenter : MonoBehaviour
    {
        private ILANNetworkService _networkService;
        private MainMenuView _view;
        private CancellationToken _destroyCancellationToken;
        private bool _isInitialized;

        public void Initialize(ILANNetworkService networkService, MainMenuView view, CancellationToken destroyCancellationToken)
        {
            if (_isInitialized)
                throw new InvalidOperationException($"[MainMenuPresenter] {gameObject.name} is already initialized.");

            _networkService = networkService ?? throw new ArgumentNullException(nameof(networkService));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _destroyCancellationToken = destroyCancellationToken;

            _view.OnHostRequested += HandleHostRequested;
            _view.OnConnectRequested += HandleConnectRequested;

            _isInitialized = true;
        }

        private void OnDestroy()
        {
            if (!_isInitialized || _view == null) return;

            _view.OnHostRequested -= HandleHostRequested;
            _view.OnConnectRequested -= HandleConnectRequested;
        }

        private void HandleHostRequested(string ip, string port)
            => ExecuteHostAsync(port).Forget();

        private void HandleConnectRequested(string ip, string port)
            => ExecuteConnectAsync(ip, port).Forget();

        private async UniTask ExecuteHostAsync(string portString)
        {
            _view.SetInteractable(false);
            _view.UpdateStatus("Setting up host...");

            if (!ushort.TryParse(portString, out var port))
            {
                _view.UpdateStatus("Error: Invalid port format");
                _view.SetInteractable(true);
                return;
            }

            _networkService.SetPort(port);
            _view.UpdateStatus("Initializing host...");

            var result = await _networkService.StartHostAsync(_destroyCancellationToken);
            HandleResult(result, "Host started");
        }

        private async UniTask ExecuteConnectAsync(string ipString, string portString)
        {
            _view.SetInteractable(false);
            _view.UpdateStatus("Configuring connection...");

            if (!IPAddress.TryParse(ipString, out var ipAddress))
            {
                _view.UpdateStatus("Error: Invalid IP format");
                _view.SetInteractable(true);
                return;
            }

            if (!ushort.TryParse(portString, out var port))
            {
                _view.UpdateStatus("Error: Invalid port format");
                _view.SetInteractable(true);
                return;
            }

            var addressResult = _networkService.SetAddress(ipAddress);
            if (addressResult.IsError)
            {
                _view.UpdateStatus($"Error: {addressResult.Message}");
                _view.SetInteractable(true);
                return;
            }

            _networkService.SetPort(port);
            _view.UpdateStatus("Connecting to server...");

            var connectResult = await _networkService.StartLANClientAsync(_destroyCancellationToken);
            HandleResult(connectResult, "Connected successfully");
        }

        private void HandleResult(Result result, string successMessage)
        {
            if (this == null) return;

            if (result.IsSuccess) _view.UpdateStatus(successMessage);
            else
            {
                _view.UpdateStatus($"Error: {result.Message}");
                _view.SetInteractable(true);
            }
        }
    }
}