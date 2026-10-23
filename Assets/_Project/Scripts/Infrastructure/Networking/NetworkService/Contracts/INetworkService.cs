using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using FishNet.Connection;
using FishNet.Managing.Server;
using R3;
using Shared.SL;
using Result = Utils.Result;

namespace Infrastructure.Networking
{
    /// <summary>
    /// Defines the contract for a network service responsible for managing connection lifecycles.
    /// </summary>
    public interface INetworkService : IDisposable, IService
    {
        public bool IsHost { get; }
        public bool IsClient { get; }
        public bool IsServer { get; }
        
        public Observable<Unit> OnHostStart { get; }
        public Observable<Unit> OnClientStart { get; }
        public Observable<Result> OnError { get; }
        
        UniTask<Result> StartHostAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Disconnects a specific client from the server.
        /// </summary>
        /// <param name="connection">The network connection of the player to kick.</param>
        /// <param name="kickReason">The reason for disconnecting the player.</param>
        Result KickMember(NetworkConnection connection, KickReason kickReason);

        /// <summary>
        /// Gracefully shuts down the current network session.
        /// </summary>
        void Shutdown();
    }
}