using FishNet.Managing;
using Shared.SL;

namespace Infrastructure.Networking
{
    public class NetworkManagerHandler : IService
    {
        public NetworkManagerHandler(NetworkManager networkManager)
        {
            NetworkManager = networkManager;
        }
        
        public NetworkManager NetworkManager { get; }
    }
}