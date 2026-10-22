using Gameplay.Systems;
using Infrastructure.Networking;
using Shared.SL;
using UnityEngine;

namespace Root
{
    public class PlayerMovementEntrypoint : SceneEntrypointBase
    {
        [SerializeField] private ClientJoinHandler _clientJoinHandler;
        
        protected override void OnBoot(IServiceLocator serviceLocator)
        {
            serviceLocator.TryGetService<NetworkManagerHandler>(out NetworkManagerHandler networkManagerHandler);
            _clientJoinHandler.Construct(networkManagerHandler.NetworkManager);
        }
    }
}
