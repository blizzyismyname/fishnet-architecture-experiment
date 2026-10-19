using System.Net;
using System.Threading;
using Cysharp.Threading.Tasks;
using Utils;

namespace Infrastructure.Networking
{
    public interface ILANNetworkService : INetworkService
    {
        UniTask<Result> StartLANClientAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Sets the IP address of the target server.
        /// </summary>
        /// <param name="address">The server IP address.</param>
        Result SetAddress(IPAddress address);

        /// <summary>
        /// Sets the port used to connect to the server.
        /// </summary>
        /// <param name="port">The server port.</param>
        void SetPort(ushort port);
    }
}