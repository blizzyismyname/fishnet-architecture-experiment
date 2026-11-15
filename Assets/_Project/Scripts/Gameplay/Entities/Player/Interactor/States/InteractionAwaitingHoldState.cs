namespace Gameplay.Entities.Player
{
    /// <summary>
    /// A target that supports both kinds is ambiguous until the press proves
    /// itself: holding past the threshold promotes it to the delayed interaction,
    /// releasing earlier leaves the instant one.
    /// </summary>
    public sealed class InteractionAwaitingHoldState : InteractionStateBase
    {
        public InteractionAwaitingHoldState(InteractionContext context, InteractionStateMachine machine)
            : base(context, machine)
        {
        }

        public override void Tick()
        {
            Context.TrackHold(Context.DeltaTime);
            if (!Context.HasHoldThresholdElapsed) return;

            DispatchDelayed();
        }

        public override void OnInteractionStop() => DispatchInstant();

        private void DispatchDelayed()
        {
            if (!Context.TryRefreshDirection())
            {
                Machine.End();
                return;
            }

            Context.DispatchStartDelayed();
            Machine.ChangeState(InteractionState.Holding);
        }

        /// <summary>
        /// A tap keeps the session open: the instant interaction still has to be
        /// confirmed by the server before its start and end are published.
        /// </summary>
        private void DispatchInstant()
        {
            if (!Context.TryRefreshDirection())
            {
                Machine.End();
                return;
            }

            Context.DispatchInstant();
            Machine.ChangeState(InteractionState.Idle);
        }
    }
}
