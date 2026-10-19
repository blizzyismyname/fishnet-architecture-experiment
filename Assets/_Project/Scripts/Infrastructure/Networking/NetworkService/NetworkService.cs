using System;
using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Server;
using Steamworks;
using Steamworks.Data;
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    public class NetworkService : ILANNetworkService, ISteamNetworkService
    {
        private readonly FishNetConnectionService _connectionService;
        private readonly SteamLobbyService _lobbyService;

        public event Action<Lobby> OnLobbyEntered
        {
            add => _lobbyService.OnLobbyEntered += value;
            remove => _lobbyService.OnLobbyEntered -= value;
        }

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

        private async void HandleLobbyEntered(Lobby lobby)
        {
            if (!_lobbyService.IsLobbyOwner)
            {
                _connectionService.SetTargetSteamID(lobby.Owner.Id.Value);
                await _connectionService.StartSteamClientAsync();
            }
        }

        public async UniTask<Result> StartHostAsync(CancellationToken cancellationToken = default)
        {
            var result = await _connectionService.StartHostAsync(cancellationToken);
            if (!result.IsSuccess)
                return result;
            
            return await _lobbyService.CreateLobbyAsync();
        }

        public async UniTask<Result> StartLANClientAsync(CancellationToken cancellationToken = default)
        {
            return await _connectionService.StartLANClientAsync(cancellationToken);
        }

        public void Shutdown()
        {
            _connectionService.Shutdown();
            _lobbyService.LeaveLobby();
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

        public Result LeaveLobby()
        {
            return _lobbyService.LeaveLobby();
        }
    }
}