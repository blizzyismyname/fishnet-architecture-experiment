using Gameplay.Configs;
using Shared.StateMachine;
using UnityEngine;
using Utils;

namespace Gameplay.Entities.Player
{
    public class JumpState : IState<TickData>
    {
        private readonly Locomotion _locomotion;
        private readonly InputBuffer _jumpBuffer;
        private readonly CoyoteTime _coyoteTime;
        private readonly PlayerConfig _config;

        public JumpState(
            Locomotion locomotion,
            InputBuffer jumpBuffer,
            CoyoteTime coyoteTime,
            PlayerConfig config)
        {
            _locomotion = locomotion;
            _jumpBuffer = jumpBuffer;
            _coyoteTime = coyoteTime;
            _config = config;
        }

        public bool IsSatisfied(TickData arg) => true;

        public void Enter(TickData arg)
        {
            _coyoteTime.SetIsJumping(true);

            _jumpBuffer.Reset();
            _coyoteTime.Reset();

            _locomotion.SetVelocity(
                Vector3.up,
                _config.JumpTakeoffVelocity,
                axesToUpdate: Locomotion.AxisMask.Y);
        }

        public void Tick(TickData arg) { }
        public void FixedTick(TickData arg) { }

        public void Exit(TickData arg)
        {
            _coyoteTime.SetIsJumping(false);
        }
    }
}