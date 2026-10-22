using System.Collections.Generic;
using Gameplay.Configs;
using Shared.StateMachine;

namespace Gameplay.Entities.Player
{
    public static class StateMachineBuilder
    {
        public static StateMachine<PlayerState, TickData> BuildStateMachine(
            StateMachineDependencies ctx,
            PlayerConfig config,
            TickData initStateStateArg)
        {
            var states = new Dictionary<PlayerState, IState<TickData>>
            {
                [PlayerState.Idle]   = new IdleState(ctx.Locomotion, config),
                [PlayerState.Walk]   = new WalkState(ctx.Locomotion, config),
                [PlayerState.Sprint] = new SprintState(ctx.Locomotion, config),
                [PlayerState.Crouch] = new CrouchState(ctx.Locomotion, ctx.CeilingChecker, config),
                [PlayerState.Fall]   = new FallState(ctx.Locomotion, config),
                [PlayerState.Jump]   = new JumpState(ctx.Locomotion, ctx.JumpBuffer, ctx.CoyoteTime, config)
            };

            return new StateMachine<PlayerState, TickData>(
                states,
                PlayerState.Idle,
                initStateStateArg
            );
        }

        public static Selector<PlayerState, TickData> BuildSelector(
            StateMachineDependencies stateMachineDependencies,
            StateMachine<PlayerState, TickData> stateMachine)
        {
            var transitionBuilder = new TransitionBuilder<PlayerState, TickData>();

            transitionBuilder.Register(
                PlayerState.Jump,
                PlayerStateExtensions.AllExceptJumpHashSet(),
                ctx => (ctx.JumpBuffered && ctx.IsGrounded) || (ctx.HasCoyoteTime && ctx.JumpBuffered),
                60);

            transitionBuilder.Register(
                PlayerState.Fall,
                PlayerStateExtensions.AllHashSet(),
                ctx => !ctx.IsGrounded,
                50);

            transitionBuilder.Register(
                PlayerState.Crouch,
                PlayerStateExtensions.AllHashSet(),
                ctx => ctx.CrouchPressed,
                40);

            transitionBuilder.Register(
                PlayerState.Sprint,
                PlayerStateExtensions.AllHashSet(),
                ctx => ctx.MoveInput.sqrMagnitude > float.Epsilon &&
                       ctx.SprintPressed && ctx.CanSprint,
                20);

            transitionBuilder.Register(
                PlayerState.Walk,
                PlayerStateExtensions.AllHashSet(),
                ctx => ctx.MoveInput.sqrMagnitude > float.Epsilon,
                10);

            transitionBuilder.Register(
                PlayerState.Idle,
                PlayerStateExtensions.AllHashSet(),
                _ => true,
                0);

            var transitions = transitionBuilder.Build();

            return new Selector<PlayerState, TickData>(transitions, stateMachine);
        }

        public readonly struct StateMachineDependencies
        {
            public readonly Locomotion Locomotion;
            public readonly InputBuffer JumpBuffer;
            public readonly CoyoteTime CoyoteTime;
            public readonly SurfaceChecker CeilingChecker;

            public StateMachineDependencies(
                Locomotion locomotion,
                InputBuffer jumpBuffer,
                CoyoteTime coyoteTime,
                SurfaceChecker ceilingChecker)
            {
                Locomotion = locomotion;
                JumpBuffer = jumpBuffer;
                CoyoteTime = coyoteTime;
                CeilingChecker = ceilingChecker;
            }
        }
    }
}