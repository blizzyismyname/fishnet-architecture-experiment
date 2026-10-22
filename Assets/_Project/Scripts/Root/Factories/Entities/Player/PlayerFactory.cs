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
        private readonly PlayerConfig _config;
        private readonly GameInput _gameInput;

        public PlayerFactory(NetworkObject prefab, PlayerConfig config, GameInput gameInput)
        {
            _prefab = prefab;
            _config = config;
            _gameInput = gameInput;
        }

        public NetworkObject Create()
        {
            var instance = Object.Instantiate(_prefab);
            var player = instance.GetComponent<Player>();
            var cc = instance.GetComponent<CharacterController>();
            var input = _gameInput;

            var locomotion = new Locomotion(cc, instance.transform);
            var coyoteTime = new CoyoteTime(_config);
            var jumpBuffer = new InputBuffer(() => input.Jump, () => _config.JumpBufferTime);
            var ceilingChecker = new SurfaceChecker(_config.CeilingCheckerConfig, instance.transform);

            var dependencies = new StateMachineBuilder.StateMachineDependencies(
                locomotion,
                jumpBuffer,
                coyoteTime,
                ceilingChecker
            );

            var initialStateData = new TickData();
            var stateMachine = StateMachineBuilder.BuildStateMachine(dependencies, _config, initialStateData);
            var selector = StateMachineBuilder.BuildSelector(dependencies, stateMachine);

            player.Construct(
                cc,
                input,
                locomotion,
                stateMachine,
                selector,
                coyoteTime,
                jumpBuffer
            );

            return instance;
        }
    }
}