using Gameplay.Configs;
using Shared.StateMachine;
using UnityEngine;
using Utils;

namespace Gameplay.Entities.Player
{
    public class FallState : IState<TickData>
    {
        private readonly Locomotion _locomotion;
        private readonly PlayerConfig _config;

        private float _maxSpeed;

        public FallState(Locomotion locomotion, PlayerConfig config)
        {
            _locomotion = locomotion;
            _config = config;
        }

        public bool IsSatisfied(TickData arg) => true;

        public void Enter(TickData arg)
        {
            _maxSpeed = new Vector3(_locomotion.Velocity.x, 0f, _locomotion.Velocity.z).magnitude;
        }

        public void Tick(TickData arg)
        {
            if (arg.MoveInput.sqrMagnitude > float.Epsilon * float.Epsilon)
                Accelerate(arg);
            else
                Decelerate(arg);

            _locomotion.AddVelocity(
                Vector3.down,
                _config.GravitationalAcceleration * arg.DeltaTime);
        }

        private void Accelerate(TickData arg)
        {
            _locomotion.InterpolateVelocity(
                arg.MoveInput.ToXZ(),
                _maxSpeed,
                arg.DeltaTime,
                _config.AirAccelerationMode,
                _config.AirAccelerationTime);
        }

        private void Decelerate(TickData arg)
        {
            _locomotion.InterpolateVelocity(
                Vector3.zero,
                0f,
                arg.DeltaTime,
                _config.AirAccelerationMode,
                _config.AirDecelerationTime);
        }

        public void FixedTick(TickData arg) { }
        public void Exit(TickData arg) { }
    }
}