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
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    internal class FishNetConnectionService
    {
        private readonly NetworkManager _networkManager;
        private readonly Multipass _multipass;
        private readonly FishyFacepunch.FishyFacepunch _facepunch;
        private readonly Tugboat _tugboat;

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
                
        public async UniTask<Result> StartHostAsync(
            CancellationToken cancellationToken = default)
        {
            var result = await StartServerAsync(cancellationToken);
            
            if (result.Type != Result.ResultType.Ok)
                return result;

            return await StartClientAsync((typeof(Tugboat)), cancellationToken);
        }

        public async UniTask<Result> StartSteamClientAsync(
            CancellationToken cancellationToken = default)
        {
            return await StartClientAsync((typeof(FishyFacepunch.FishyFacepunch)), cancellationToken);
        }
        
        public async UniTask<Result> StartLANClientAsync(
            CancellationToken cancellationToken = default)
        {
            return await StartClientAsync((typeof(Tugboat)), cancellationToken);
        }

        #region Core Connection Logic
        
        private async UniTask<Result> StartServerAsync(
            CancellationToken cancellationToken = default)
        {
            using var timeoutCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(STARTUP_TIMEOUT_SECONDS));

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token);

            var source = new UniTaskCompletionSource<Result>();


            void OnServerState(ServerConnectionStateArgs args)
            {
                switch (args.ConnectionState)
                {
                    case LocalConnectionState.Started:
                        source.TrySetResult(Result.Ok());
                        break;

                    case LocalConnectionState.Stopped:
                        source.TrySetResult(
                            Result.Error("Failed to start the server."));
                        break;
                }
            }

            var serverManager = _networkManager.ServerManager;
            var success = false;

            serverManager.OnServerConnectionState += OnServerState;

            try
            {
                linkedCts.Token.ThrowIfCancellationRequested();

                if (!serverManager.StartConnection())
                    return Result.Error("Failed to start the server.");

                var result = await source.Task.AttachExternalCancellation(
                    linkedCts.Token);
                success = result.Type == Result.ResultType.Ok;
                return result;
            }
            catch (OperationCanceledException)
            {
                if (timeoutCts.IsCancellationRequested &&
                    !cancellationToken.IsCancellationRequested)
                    return Result.Error("Connection startup timed out.");

                return Result.Error("Connection startup was cancelled.");
            }
            catch (Exception e)
            {
                return Result.Error(e.Message);
            }
            finally
            {
                serverManager.OnServerConnectionState -= OnServerState;

                if (!success)
                {
                    if (serverManager.Started)
                        serverManager.StopConnection(false);
                }
            }
        }
        
        private async UniTask<Result> StartClientAsync(
            Type clientTransportType,
            CancellationToken cancellationToken = default)
        {
            using var timeoutCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(STARTUP_TIMEOUT_SECONDS));

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token);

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
                            Result.Error("Failed to start the client."));
                        break;
                }
            }

            var clientManager = _networkManager.ClientManager;
            var success = false;

            _multipass.SetClientTransport(clientTransportType);
            
            clientManager.OnClientConnectionState += OnClientState;

            try
            {
                if (!clientManager.StartConnection())
                    return Result.Error("Connection startup failed.");

                var result = await source.Task.AttachExternalCancellation(
                    linkedCts.Token);
                success = result.Type == Result.ResultType.Ok;
                return result;
            }
            catch (OperationCanceledException)
            {
                if (timeoutCts.IsCancellationRequested &&
                    !cancellationToken.IsCancellationRequested)
                    return Result.Error("Connection startup timed out.");

                return Result.Error("Connection startup was cancelled.");
            }
            catch (Exception e)
            {
                return Result.Error(e.Message);
            }
            finally
            {
                clientManager.OnClientConnectionState -= OnClientState;

                if (!success)
                {
                    if (clientManager.Started)
                        clientManager.StopConnection();
                }
            }
        }
        
        #endregion

        public void Shutdown()
        {
            if (_networkManager.ClientManager.Started)
                _networkManager.ClientManager.StopConnection();

            if (_networkManager.ServerManager.Started)
                _networkManager.ServerManager.StopConnection(true);
        }
        
        public Result KickMember(NetworkConnection connection, KickReason kickReason)
        {
            if (!_networkManager.ServerManager.Started)
                return Result.Error("Server is not started.");

            if (!_networkManager.IsServerStarted)
                return Result.Error("Only the host can kick members.");

            if (connection == null)
                return Result.Error("Connection cannot be null.");

            if (connection.IsHost)
                return Result.Error("Cannot kick the host.");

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