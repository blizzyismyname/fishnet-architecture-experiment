using System.Collections.Generic;
using Shared.StateMachine;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Drives the client interaction flow. Callers only report that the press
    /// started or stopped; the active state decides what that means, so no
    /// argument ever crosses this boundary.
    /// </summary>
    public sealed class InteractionStateMachine
    {
        private readonly InteractionContext _context;
        private readonly StateMachine<InteractionState> _machine;

        public InteractionStateMachine(InteractionContext context)
        {
            _context = context;

            var states = new Dictionary<InteractionState, IState>
            {
                [InteractionState.Idle] = new InteractionIdleState(context, this),
                [InteractionState.AwaitingHold] = new InteractionAwaitingHoldState(context, this),
                [InteractionState.Holding] = new InteractionHoldingState(context, this)
            };

            _machine = new StateMachine<InteractionState>(states, InteractionState.Idle);
        }

        public InteractionState State => _machine.StateType;

        public void SendStart() => CurrentState?.OnInteractionStart();

        public void SendStop() => CurrentState?.OnInteractionStop();

        public void Tick(float deltaTime)
        {
            _context.DeltaTime = deltaTime;
            _machine.Tick();
        }

        /// <summary>
        /// The server accepted the interaction. Only then do visuals get the start
        /// event, so nothing is published for an interaction that never ran.
        /// </summary>
        public void NotifyStarted() => _context.NotifyStarted();

        /// <summary>
        /// The server closed the session, either because the target completed or
        /// because it was released. The target is dropped without sending a stop,
        /// so a completed interaction keeps the progress it just finished.
        /// </summary>
        public void End()
        {
            _context.End();
            ChangeState(InteractionState.Idle);
        }

        public void ChangeState(InteractionState state)
        {
            if (State == state) return;

            _machine.ChangeState(state);
        }

        private IInteractionState CurrentState => _machine.CurrentState as IInteractionState;
    }
}
