using FishNet.Object;
using Shared.Factories;
using UnityEngine;

namespace Infrastructure.Networking.Pooling
{
    public class DefaultNetworkObjectFactory : IFactory<NetworkObject>
    {
        private readonly NetworkObject _prefab;

        public DefaultNetworkObjectFactory(NetworkObject prefab)
        {
            _prefab = prefab;
        }

        public NetworkObject Create()
        {
            return Object.Instantiate(_prefab);
        }
    }
}
