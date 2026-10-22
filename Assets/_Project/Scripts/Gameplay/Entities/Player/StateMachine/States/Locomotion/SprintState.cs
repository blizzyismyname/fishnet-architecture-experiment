using Gameplay.Configs;
using Shared.StateMachine;
using UnityEngine;
using Utils;

namespace Gameplay.Entities.Player
{
    public class SprintState : IState<TickData>
    {
        private readonly Locomotion _locomotion;
        private readonly PlayerConfig _config;

        public SprintState(Locomotion locomotion, PlayerConfig config)
        {
            _locomotion = locomotion;
            _config = config;
        }

        public bool IsSatisfied(TickData arg) => true;

        public void Enter(TickData arg) { }

        public void Tick(TickData arg)
        {
            _locomotion.InterpolateVelocity(
                arg.MoveInput.ToXZ(),
                _config.SprintVelocity,
                arg.DeltaTime,
                _config.SprintAccelerationMode,
                _config.SprintAccelerationTime);

            _locomotion.SetVelocity(
                Vector3.down,
                _config.GroundedGravitationalVelocity,
                axesToUpdate: Locomotion.AxisMask.Y);
        }

        public void FixedTick(TickData arg) { }
        public void Exit(TickData arg) { }
    }
}