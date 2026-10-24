using System;
using Cysharp.Threading.Tasks;
using Steamworks;
using Steamworks.Data;
using UnityEngine;
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    internal class SteamLobbyService : IDisposable
    {
        public event Action<Lobby> OnLobbyEntered;

        private Lobby? _lobby;

        public SteamId SteamId => SteamClient.SteamId;
        public bool IsLobbyOwner => _lobby?.Owner.Id == SteamClient.SteamId;
        public ulong? LobbyId => _lobby?.Id;

        public SteamLobbyService()
        {
            RegisterHandlers();
        }

        public void Dispose()
        {
            UnregisterHandlers();
            LeaveLobby();
        }

        public async UniTask<Result> CreateLobbyAsync()
        {
            if (_lobby.HasValue)
                return Result.Error("Already in a lobby.");

            Debug.Log("[Steam] Creating lobby...");

            try
            {
                var lobby = await SteamMatchmaking.CreateLobbyAsync();

                if (!lobby.HasValue)
                    return Result.Error("Lobby creation failed.");

                Debug.Log($"[Steam] Lobby created: {lobby.Value.Id}.");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return Result.Error(e.Message);
            }

            return Result.Ok();
        }

        public Result LeaveLobby()
        {
            if (!_lobby.HasValue)
                return Result.Error("Not in a lobby.");

            Debug.Log($"[Steam] Leaving lobby {_lobby.Value.Id}.");
            _lobby?.Leave();
            _lobby = null;
            return Result.Ok();
        }

        private void RegisterHandlers()
        {
            SteamFriends.OnGameLobbyJoinRequested += HandleGameLobbyJoinRequested;
            SteamMatchmaking.OnLobbyCreated += HandleLobbyCreated;
            SteamMatchmaking.OnLobbyEntered += HandleLobbyEntered;
        }

        private void UnregisterHandlers()
        {
            SteamFriends.OnGameLobbyJoinRequested -= HandleGameLobbyJoinRequested;
            SteamMatchmaking.OnLobbyCreated -= HandleLobbyCreated;
            SteamMatchmaking.OnLobbyEntered -= HandleLobbyEntered;
        }

        private void HandleGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
        {
            Debug.Log($"[Steam] Friend {steamId} invited, joining lobby {lobby.Id}...");

            try
            {
                lobby.Join();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void HandleLobbyCreated(Steamworks.Result result, Lobby lobby)
        {
            if (result != Steamworks.Result.OK)
            {
                Debug.LogError($"[Steam] Lobby creation failed: {result}.");
                return;
            }

            lobby.SetJoinable(true);
            lobby.SetFriendsOnly();
        }

        private void HandleLobbyEntered(Lobby lobby)
        {
            if (_lobby.HasValue)
            {
                Debug.LogWarning($"[Steam] Already in a lobby, leaving extra lobby {lobby.Id}.");
                lobby.Leave();
                return;
            }

            _lobby = lobby;
            Debug.Log($"[Steam] Entered lobby {lobby.Id}.");
            OnLobbyEntered?.Invoke(lobby);
        }
    }
}
