namespace Gameplay.Entities.Player
{
    /// <summary>
    /// The delayed interaction is running on the server. Aim is tracked until
    /// release, or until the server reports that the target completed.
    /// </summary>
    public sealed class InteractionHoldingState : InteractionStateBase
    {
        public InteractionHoldingState(InteractionContext context, InteractionStateMachine machine)
            : base(context, machine)
        {
        }

        public override void Tick() => Context.SyncDirection();

        public override void OnInteractionStop()
        {
            Context.DispatchStop();
            Machine.End();
        }
    }
}
