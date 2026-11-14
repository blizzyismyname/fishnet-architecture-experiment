using FishNet.Connection;
using FishNet.Managing;
using FishNet.Transporting;
using UnityEngine;

namespace Gameplay.Systems
{
    public class ClientJoinHandler : MonoBehaviour
    {
        [SerializeField] private GameObject _playerPrefab;
        
        private NetworkManager _networkManager;

        public void Construct(NetworkManager networkManager)
        {
            _networkManager = networkManager;
            _networkManager.ServerManager.OnRemoteConnectionState += HandleRemoteConnectionState;

            var clientConnections = _networkManager.ServerManager.Clients.Values;
            foreach (var conn in clientConnections)
            {
                SpawnPlayer(conn);
            }
        }
        
        private void HandleRemoteConnectionState(NetworkConnection conn, RemoteConnectionStateArgs args)
        {
            if (args.ConnectionState == RemoteConnectionState.Started)
            {
                Debug.Log($"Client {conn.ClientId} connected");
                SpawnPlayer(conn);
            }
            else if (args.ConnectionState == RemoteConnectionState.Stopped)
            {
                Debug.Log($"Client {conn.ClientId} disconnected");
            }
        }

        private void SpawnPlayer(NetworkConnection conn)
        {
            var nob = _networkManager.GetPooledInstantiated(_playerPrefab, true);
            _networkManager.ServerManager.Spawn(nob, conn);
        }
    }
}
