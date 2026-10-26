using FishNet.Object;
using Gameplay.Configs;
using Gameplay.Entities;
using Gameplay.Entities.Player;
using Infrastructure;
using Shared.Factories;
using UnityEngine;

namespace Root.Factories
{
    public class PlayerFactory : IFactory<NetworkObject>
    {
        private readonly NetworkObject _prefab;
        private readonly PlayerConfig _playerConfig;
        private readonly CameraConfig _cameraConfig;
        private readonly GameInput _gameInput;

        public PlayerFactory(NetworkObject prefab, PlayerConfig playerConfig, CameraConfig cameraConfig, GameInput gameInput)
        {
            _prefab = prefab;
            _playerConfig = playerConfig;
            _cameraConfig = cameraConfig;
            _gameInput = gameInput;
        }

        public NetworkObject Create()
        {
            var instance = Object.Instantiate(_prefab);
            var player = instance.GetComponent<Player>();
            var cc = instance.GetComponent<CharacterController>();
            var cameraController = instance.GetComponent<CameraController>();
            var viewAngles = instance.GetComponent<ViewAngles>();

            var locomotion = new Locomotion(cc, instance.transform);
            var coyoteTime = new CoyoteTime(_playerConfig);
            var jumpBuffer = new InputBuffer(() => _gameInput.Jump, () => _playerConfig.JumpBufferTime);
            var ceilingChecker = new SurfaceChecker(_playerConfig.CeilingCheckerConfig, instance.transform);

            var dependencies = new StateMachineBuilder.StateMachineDependencies(
                locomotion,
                jumpBuffer,
                coyoteTime,
                ceilingChecker
            );

            var initialStateData = new TickData();
            var stateMachine = StateMachineBuilder.BuildStateMachine(dependencies, _playerConfig, initialStateData);
            var selector = StateMachineBuilder.BuildSelector(dependencies, stateMachine);

            viewAngles.Construct(_cameraConfig, _gameInput);
            
            player.Construct(
                cc,
                _gameInput,
                locomotion,
                stateMachine,
                selector,
                coyoteTime,
                jumpBuffer,
                viewAngles
            );

            cameraController.Construct(viewAngles);

            return instance;
        }
    }
}
