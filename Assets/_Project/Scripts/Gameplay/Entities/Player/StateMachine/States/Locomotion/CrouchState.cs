using Gameplay.Configs;
using Shared.StateMachine;
using UnityEngine;
using Utils;

namespace Gameplay.Entities.Player
{
    public class CrouchState : IState<TickData>
    {
        private readonly Locomotion _locomotion;
        private readonly SurfaceChecker _ceilingChecker;
        private readonly PlayerConfig _config;

        public CrouchState(Locomotion locomotion, SurfaceChecker ceilingChecker, PlayerConfig config)
        {
            _locomotion = locomotion;
            _ceilingChecker = ceilingChecker;
            _config = config;
        }

        public bool IsSatisfied(TickData arg) => !_ceilingChecker.Intersecting;

        public void Enter(TickData arg) { }

        public void Tick(TickData arg)
        {
            _ceilingChecker.Tick();

            _locomotion.InterpolateVelocity(
                arg.MoveInput.ToXZ(),
                _config.CrouchVelocity,
                arg.DeltaTime,
                _config.CrouchAccelerationMode,
                _config.CrouchAccelerationTime);

            _locomotion.SetVelocity(
                Vector3.down,
                _config.GroundedGravitationalVelocity,
                axesToUpdate: Locomotion.AxisMask.Y);
        }

        public void FixedTick(TickData arg) { }
        public void Exit(TickData arg) { }
    }
}