using Steamworks;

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
    }
}