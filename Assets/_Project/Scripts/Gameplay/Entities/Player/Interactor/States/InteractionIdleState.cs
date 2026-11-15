namespace Gameplay.Entities.Player
{
    /// <summary>
    /// No press is being processed. Starting one resolves the target and picks
    /// the phase: instant dispatches and waits for the server, delayed starts
    /// immediately, and a target that supports both defers the decision.
    /// </summary>
    public sealed class InteractionIdleState : InteractionStateBase
    {
        public InteractionIdleState(InteractionContext context, InteractionStateMachine machine)
            : base(context, machine)
        {
        }

        public override void OnInteractionStart()
        {
            if (Context.IsActive) return;
            if (!Context.TryAcquireTarget()) return;

            switch (Context.Kind)
            {
                case InteractionKind.Instant:
                    Context.DispatchInstant();
                    break;

                case InteractionKind.Delayed:
                    Context.DispatchStartDelayed();
                    Machine.ChangeState(InteractionState.Holding);
                    break;

                case InteractionKind.Both:
                    Machine.ChangeState(InteractionState.AwaitingHold);
                    break;
            }
        }
    }
}
