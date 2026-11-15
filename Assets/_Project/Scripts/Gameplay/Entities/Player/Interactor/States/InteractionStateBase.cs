namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Default plumbing for interaction states. The flow is signal driven, so
    /// states are always exitable and only override what they care about.
    /// </summary>
    public abstract class InteractionStateBase : IInteractionState
    {
        protected readonly InteractionContext Context;
        protected readonly InteractionStateMachine Machine;

        protected InteractionStateBase(InteractionContext context, InteractionStateMachine machine)
        {
            Context = context;
            Machine = machine;
        }

        public virtual bool IsSatisfied() => true;

        public virtual void Enter() { }
        public virtual void Tick() { }
        public virtual void FixedTick() { }
        public virtual void Exit() { }

        public virtual void OnInteractionStart() { }
        public virtual void OnInteractionStop() { }
    }
}
