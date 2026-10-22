using Gameplay.Configs;
using Shared.StateMachine;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public class IdleState : IState<TickData>
    {
        private readonly Locomotion _locomotion;
        private readonly PlayerConfig _config;

        public IdleState(Locomotion locomotion, PlayerConfig config)
        {
            _locomotion = locomotion;
            _config = config;
        }

        public bool IsSatisfied(TickData arg) => true;

        public void Enter(TickData arg)
        {
            _locomotion.SetVelocity(
                Vector3.zero,
                0,
                axesToUpdate: Locomotion.AxisMask.XZ);

            _locomotion.SetVelocity(
                Vector3.down,
                _config.GroundedGravitationalVelocity,
                axesToUpdate: Locomotion.AxisMask.Y);
        }

        public void Tick(TickData arg) { }
        public void FixedTick(TickData arg) { }
        public void Exit(TickData arg) { }
    }
}