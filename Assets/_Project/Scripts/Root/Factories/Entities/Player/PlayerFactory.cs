using FishNet.Managing.Timing;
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
        private readonly InteractorConfig _interactorConfig;
        private readonly GameInput _gameInput;
        private readonly TimeManager _timeManager;

        public PlayerFactory(
            NetworkObject prefab,
            PlayerConfig playerConfig,
            CameraConfig cameraConfig,
            InteractorConfig interactorConfig,
            GameInput gameInput,
            TimeManager timeManager)
        {
            _prefab = prefab;
            _playerConfig = playerConfig;
            _cameraConfig = cameraConfig;
            _interactorConfig = interactorConfig;
            _gameInput = gameInput;
            _timeManager = timeManager;
        }

        public NetworkObject Create()
        {
            var instance = Object.Instantiate(_prefab);
            var player = instance.GetComponent<Player>();
            var cc = instance.GetComponent<CharacterController>();
            var cameraController = instance.GetComponent<CameraController>();
            var viewAngles = instance.GetComponent<ViewAngles>();
            var interactor = instance.GetComponent<Interactor>();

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
            interactor.Construct(_gameInput, _interactorConfig, _timeManager, viewAngles);
            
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