using System;
using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Server;
using FishNet.Transporting;
using FishNet.Transporting.Multipass;
using FishNet.Transporting.Tugboat;
using UnityEngine;
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    internal class FishNetConnectionService : IDisposable
    {
        private readonly NetworkManager _networkManager;
        private readonly Multipass _multipass;
        private readonly FishyFacepunch.FishyFacepunch _facepunch;
        private readonly Tugboat _tugboat;

        private CancellationTokenSource _lifetimeCts = new();
        private bool _isStarting;

        public const int STARTUP_TIMEOUT_SECONDS = 10;

        public bool IsServer => _networkManager.IsServerStarted;
        public bool IsClient => _networkManager.IsClientStarted;
        public bool IsHost => _networkManager.IsHostStarted;

        public FishNetConnectionService(NetworkManager networkManager)
        {
            _networkManager = networkManager;
            _multipass = networkManager.TransportManager.GetTransport<Multipass>();

            _facepunch = _multipass.GetTransport<FishyFacepunch.FishyFacepunch>();
            _tugboat = _multipass.GetTransport<Tugboat>();
        }

        public void Dispose()
        {
            Shutdown();
        }

        public UniTask<Result> StartHostAsync(
            CancellationToken cancellationToken = default)
        {
            return RunExclusiveAsync(() => StartHostInternalAsync(cancellationToken));
        }

        public UniTask<Result> StartSteamClientAsync(
            CancellationToken cancellationToken = default)
        {
            return RunExclusiveAsync(() =>
                StartClientAsync(typeof(FishyFacepunch.FishyFacepunch), cancellationToken));
        }

        public UniTask<Result> StartLANClientAsync(
            CancellationToken cancellationToken = default)
        {
            return RunExclusiveAsync(() =>
                StartClientAsync(typeof(Tugboat), cancellationToken));
        }

        #region Core Connection Logic

        private async UniTask<Result> RunExclusiveAsync(Func<UniTask<Result>> start)
        {
            if (_isStarting)
                return Result.Error("Startup is already in progress.");

            _isStarting = true;

            try
            {
                return await start();
            }
            finally
            {
                _isStarting = false;
            }
        }

        private async UniTask<Result> StartHostInternalAsync(
            CancellationToken cancellationToken)
        {
            var serverResult = await StartServerAsync(cancellationToken);

            if (serverResult.Type != Result.ResultType.Ok)
                return serverResult;

            var clientResult = await StartClientAsync(typeof(Tugboat), cancellationToken);

            if (clientResult.Type != Result.ResultType.Ok)
            {
                Debug.Log("[Connection] Rolling back host startup.");
                Shutdown();
            }

            return clientResult;
        }

        private async UniTask<Result> StartServerAsync(
            CancellationToken cancellationToken)
        {
            using var timeoutCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(STARTUP_TIMEOUT_SECONDS));

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token,
                _lifetimeCts.Token);

            var source = new UniTaskCompletionSource<Result>();

            void OnServerState(ServerConnectionStateArgs args)
            {
                if (_multipass.GetTransport(args.TransportIndex) != _tugboat)
                    return;

                switch (args.ConnectionState)
                {
                    case LocalConnectionState.Started:
                        source.TrySetResult(Result.Ok());
                        break;

                    case LocalConnectionState.Stopped:
                        source.TrySetResult(
                            Result.Error("Server connection stopped during startup."));
                        break;
                }
            }

            var serverManager = _networkManager.ServerManager;
            var started = false;
            var success = false;

            serverManager.OnServerConnectionState += OnServerState;

            try
            {
                linkedCts.Token.ThrowIfCancellationRequested();

                if (!serverManager.StartConnection())
                    return Result.Error("Server StartConnection returned false.");

                started = true;

                var result = await source.Task.AttachExternalCancellation(
                    linkedCts.Token);
                success = result.Type == Result.ResultType.Ok;
                return result;
            }
            catch (OperationCanceledException)
            {
                if (timeoutCts.IsCancellationRequested &&
                    !cancellationToken.IsCancellationRequested)
                    return Result.Error(
                        $"Server startup timed out after {STARTUP_TIMEOUT_SECONDS}s.");

                return Result.Error("Server startup cancelled.");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return Result.Error(e.Message);
            }
            finally
            {
                serverManager.OnServerConnectionState -= OnServerState;

                if (started && !success)
                    serverManager.StopConnection(false);
            }
        }

        private async UniTask<Result> StartClientAsync(
            Type clientTransportType,
            CancellationToken cancellationToken)
        {
            using var timeoutCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(STARTUP_TIMEOUT_SECONDS));

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token,
                _lifetimeCts.Token);

            var source = new UniTaskCompletionSource<Result>();

            void OnClientState(ClientConnectionStateArgs args)
            {
                switch (args.ConnectionState)
                {
                    case LocalConnectionState.Started:
                        source.TrySetResult(Result.Ok());
                        break;

                    case LocalConnectionState.Stopped:
                        source.TrySetResult(
                            Result.Error("Client connection stopped during startup."));
                        break;
                }
            }

            var clientManager = _networkManager.ClientManager;
            var started = false;
            var success = false;

            _multipass.SetClientTransport(clientTransportType);

            clientManager.OnClientConnectionState += OnClientState;

            try
            {
                linkedCts.Token.ThrowIfCancellationRequested();

                if (!clientManager.StartConnection())
                    return Result.Error("Client StartConnection returned false.");

                started = true;

                var result = await source.Task.AttachExternalCancellation(
                    linkedCts.Token);
                success = result.Type == Result.ResultType.Ok;
                return result;
            }
            catch (OperationCanceledException)
            {
                if (timeoutCts.IsCancellationRequested &&
                    !cancellationToken.IsCancellationRequested)
                    return Result.Error(
                        $"Client startup timed out after {STARTUP_TIMEOUT_SECONDS}s.");

                return Result.Error("Client startup cancelled.");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return Result.Error(e.Message);
            }
            finally
            {
                clientManager.OnClientConnectionState -= OnClientState;

                if (started && !success)
                    clientManager.StopConnection();
            }
        }

        #endregion

        public void Shutdown()
        {
            var previousCts = _lifetimeCts;
            _lifetimeCts = new CancellationTokenSource();
            previousCts.Cancel();

            if (_networkManager.ClientManager.Started)
                _networkManager.ClientManager.StopConnection();

            if (_networkManager.ServerManager.Started)
                _networkManager.ServerManager.StopConnection(true);
        }

        public Result KickMember(NetworkConnection connection, KickReason kickReason)
        {
            if (!_networkManager.IsServerStarted)
                return Result.Error("Server is not started.");

            if (connection == null)
                return Result.Error("Connection cannot be null.");

            if (connection.IsHost)
                return Result.Error("Cannot kick the host.");

            Debug.Log($"[Connection] Kicking client {connection.ClientId} ({kickReason}).");
            _networkManager.ServerManager.Kick(connection, kickReason);
            return Result.Ok();
        }

        public Result SetTargetSteamID(ulong targetSteamID)
        {
            if (targetSteamID == 0)
                return Result.Error("Target Steam ID cannot be zero.");

            _facepunch.SetClientAddress(targetSteamID.ToString());

            return Result.Ok();
        }

        public Result SetAddress(IPAddress address)
        {
            if (address == null)
                return Result.Error("Address cannot be null.");

            _tugboat.SetClientAddress(address.ToString());
            return Result.Ok();
        }

        public void SetPort(ushort port)
        {
            _tugboat.SetPort(port);
        }
    }
}
