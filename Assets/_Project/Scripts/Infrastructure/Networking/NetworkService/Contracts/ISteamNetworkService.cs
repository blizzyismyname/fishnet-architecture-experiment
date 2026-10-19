using Cysharp.Threading.Tasks;
using Steamworks;
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    public interface ISteamNetworkService : INetworkService
    {
        /// <summary>
        /// Gets the Steam ID of the local user.
        /// </summary>
        public SteamId SteamId { get; }

        /// <summary>
        /// Gets a value indicating whether the local user is the owner of the current lobby.
        /// </summary>
        public bool IsLobbyOwner { get; }

        /// <summary>
        /// Gets the ID of the current Steam lobby, if any.
        /// </summary>
        public ulong? LobbyId { get; }

        /// <summary>
        /// Leaves the current Steam lobby.
        /// </summary>
        Result LeaveLobby();
        
        // /// <summary>
        // /// Attempts to retrieve the Steam ID associated with a network client.
        // /// </summary>
        // /// <param name="clientId">The network client ID.</param>
        // /// <param name="steamId">The associated Steam ID, if found.</param>
        // /// <returns>True if a mapping exists; otherwise, false.</returns>
        // public bool TryGetSteamId(int clientId, out ulong steamId);
        //
        // /// <summary>
        // /// Attempts to retrieve the network client ID associated with a Steam user.
        // /// </summary>
        // /// <param name="steamId">The Steam ID.</param>
        // /// <param name="clientId">The associated network client ID, if found.</param>
        // /// <returns>True if a mapping exists; otherwise, false.</returns>
        // public bool TryGetGameId(ulong steamId, out int clientId);
    }
}