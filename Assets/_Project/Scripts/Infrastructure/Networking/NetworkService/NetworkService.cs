using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Server;
using R3;
using Steamworks;
using Steamworks.Data;
using UnityEngine;
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    public class NetworkService : ILANNetworkService, ISteamNetworkService
    {
        private readonly FishNetConnectionService _connectionService;
        private readonly SteamLobbyService _lobbyService;

        private readonly Subject<Unit> _onHostStart = new();
        private readonly Subject<Unit> _onClientStart = new();
        private readonly Subject<Result> _onError = new();

        public Observable<Unit> OnHostStart => _onHostStart;
        public Observable<Unit> OnClientStart => _onClientStart;
        public Observable<Result> OnError => _onError;

        public SteamId SteamId => _lobbyService.SteamId;
        public bool IsLobbyOwner => _lobbyService.IsLobbyOwner;

        public bool IsHost => _connectionService.IsHost;
        public bool IsClient => _connectionService.IsClient;
        public bool IsServer => _connectionService.IsServer;

        public ulong? LobbyId => _lobbyService.LobbyId;

        public NetworkService(NetworkManager networkManager)
        {
            _connectionService = new FishNetConnectionService(networkManager);
            _lobbyService = new SteamLobbyService();

            _lobbyService.OnLobbyEntered += HandleLobbyEntered;
        }

        public void Dispose()
        {
            _lobbyService.OnLobbyEntered -= HandleLobbyEntered;
            _connectionService.Dispose();
            _lobbyService.Dispose();
        }

        private void HandleLobbyEntered(Lobby lobby)
        {
            if (!_lobbyService.IsLobbyOwner)
            {
                Debug.Log($"[Network] Connecting to host {lobby.Owner.Id.Value}...");
                _connectionService.SetTargetSteamID(lobby.Owner.Id.Value);
                StartSteamClientAsync().Forget();
            }
        }

        private async UniTask<Result> StartSteamClientAsync()
        {
            var result = await _connectionService.StartSteamClientAsync();

            if (!result.IsSuccess)
            {
                Debug.LogError($"[Network] Steam client failed: {result.Message}");
                _onError.OnNext(result);
                return result;
            }

            Debug.Log("[Network] Steam client connected.");
            _onClientStart.OnNext(Unit.Default);
            return result;
        }

        public async UniTask<Result> StartHostAsync(CancellationToken cancellationToken = default)
        {
            Debug.Log("[Network] Starting host...");

            var result = await _lobbyService.CreateLobbyAsync();

            if (result.IsSuccess)
                result = await _connectionService.StartHostAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                Debug.LogError($"[Network] Host failed: {result.Message}");
                _onError.OnNext(result);
                return result;
            }

            Debug.Log("[Network] Host started.");
            _onHostStart.OnNext(Unit.Default);

            return result;
        }

        public async UniTask<Result> StartLANClientAsync(CancellationToken cancellationToken = default)
        {
            Debug.Log("[Network] Starting LAN client...");

            var result = await _connectionService.StartLANClientAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                Debug.LogError($"[Network] LAN client failed: {result.Message}");
                _onError.OnNext(result);
                return result;
            }

            Debug.Log("[Network] LAN client connected.");
            _onClientStart.OnNext(Unit.Default);
            return result;
        }

        public void Shutdown()
        {
            Debug.Log("[Network] Shutting down...");
            _connectionService.Dispose();
            _lobbyService.Dispose();
        }

        public Result KickMember(NetworkConnection connection, KickReason kickReason)
        {
            return _connectionService.KickMember(connection, kickReason);
        }

        public Result SetAddress(IPAddress address)
        {
            return _connectionService.SetAddress(address);
        }

        public void SetPort(ushort port)
        {
            _connectionService.SetPort(port);
        }
    }
}
