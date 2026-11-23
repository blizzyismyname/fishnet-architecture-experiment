using System;
using System.Net;
using Cysharp.Threading.Tasks;
using Infrastructure.Networking;
using UI.View.MainMenu;
using Utils;
using UnityEngine;

namespace UI.Presenter.MainMenu
{
    public sealed class MainMenuPresenter : MonoBehaviour
    {
        private ILANNetworkService _networkService;
        private MainMenuView _view;

        public void Initialize(ILANNetworkService networkService, MainMenuView view)
        {
            _networkService = networkService;
            _view = view;

            _view.OnHostRequested += HandleHostRequested;
            _view.OnConnectRequested += HandleConnectRequested;
        }

        private void OnDestroy()
        {
            if (_view == null) return;

            _view.OnHostRequested -= HandleHostRequested;
            _view.OnConnectRequested -= HandleConnectRequested;
        }

        private void HandleHostRequested(string _, string port)
            => ExecuteHostAsync(port).Forget();

        private void HandleConnectRequested(string ip, string port)
            => ExecuteConnectAsync(ip, port).Forget();

        private async UniTask ExecuteHostAsync(string portText)
        {
            SetBusy("Setting up host...");

            if (!ushort.TryParse(portText, out var port))
            {
                Fail("Invalid port format");
                return;
            }

            _networkService.SetPort(port);
            _view.UpdateStatus("Initializing host...");

            HandleResult(await _networkService.StartHostAsync(), "Host started");
        }

        private async UniTask ExecuteConnectAsync(string ipText, string portText)
        {
            SetBusy("Configuring connection...");

            if (!IPAddress.TryParse(ipText, out var ipAddress))
            {
                Fail("Invalid IP format");
                return;
            }

            if (!ushort.TryParse(portText, out var port))
            {
                Fail("Invalid port format");
                return;
            }

            var addressResult = _networkService.SetAddress(ipAddress);
            if (addressResult.IsError)
            {
                Fail(addressResult.Message);
                return;
            }

            _networkService.SetPort(port);
            _view.UpdateStatus("Connecting to server...");

            var connectResult = await _networkService.StartLANClientAsync(destroyCancellationToken);
            HandleResult(connectResult, "Connected successfully");
        }

        private void HandleResult(Result result, string successMessage)
        {
            if (this == null) return;

            if (result.IsSuccess)
                _view.UpdateStatus(successMessage);
            else
                Fail(result.Message);
        }

        private void SetBusy(string status)
        {
            _view.SetInteractable(false);
            _view.UpdateStatus(status);
        }

        private void Fail(string message)
            => _view.UpdateStatus($"Error: {message}");
    }
}
