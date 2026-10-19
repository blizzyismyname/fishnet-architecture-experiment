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
            {
                return Result.Error("You are already in lobby, can not create while in another lobby");
            }

            try
            {
                var lobby = await SteamMatchmaking.CreateLobbyAsync();

                if (!lobby.HasValue)
                {
                    return Result.Error("Could not start steam lobby due to unexpected error");
                }
            }
            catch (Exception e)
            {
                return Result.Error($"Could not start steam lobby: {e.Message}");
            }

            return Result.Ok();
        }

        public Result LeaveLobby()
        {
            if (!_lobby.HasValue)
            {
                return Result.Error("You are not in a lobby.");
            }

            _lobby?.Leave();
            _lobby = null;
            return Result.Ok();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            SteamFriends.OnGameLobbyJoinRequested += OnLobbyJoinRequestedHandler;

            SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoin;
            SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeave;

            SteamMatchmaking.OnLobbyCreated += OnLobbyCreated;
            SteamMatchmaking.OnLobbyEntered += OnLobbyEnteredHandler;
        }

        private void UnregisterHandlers()
        {
            SteamFriends.OnGameLobbyJoinRequested -= OnLobbyJoinRequestedHandler;

            SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMemberJoin;
            SteamMatchmaking.OnLobbyMemberLeave -= OnLobbyMemberLeave;

            SteamMatchmaking.OnLobbyCreated -= OnLobbyCreated;
            SteamMatchmaking.OnLobbyEntered -= OnLobbyEnteredHandler;
        }

        private void OnLobbyJoinRequestedHandler(Lobby lobby, SteamId steamId)
        {
            try
            {
                lobby.Join();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void OnLobbyCreated(Steamworks.Result result, Lobby lobby)
        {
            lobby.SetJoinable(true);
            lobby.SetFriendsOnly();
        }

        private void OnLobbyEnteredHandler(Lobby lobby)
        {
            if (_lobby.HasValue)
            {
                lobby.Leave();
                return;
            }

            _lobby = lobby;
            OnLobbyEntered?.Invoke(lobby);
        }

        private void OnLobbyMemberJoin(Lobby lobby, Friend friend)
        {
        }

        private void OnLobbyMemberLeave(Lobby lobby, Friend friend)
        {
        }

        #endregion

        public SteamId SteamId => SteamClient.SteamId;
        public bool IsLobbyOwner => _lobby?.Owner.Id == SteamClient.SteamId;
        public ulong? LobbyId => _lobby?.Id;
    }
}