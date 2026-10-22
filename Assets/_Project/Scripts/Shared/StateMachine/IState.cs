namespace Shared.StateMachine
{
    public interface IState
    {
        /// <summary>
        ///     Tells if state is satisfied and can exit
        /// </summary>
        bool IsSatisfied();

        void Enter();
        void Tick();
        void FixedTick();
        void Exit();
    }

    public interface IState<in TArg>
    {
        /// <summary>
        ///     Tells if state is satisfied and can exit
        /// </summary>
        bool IsSatisfied(TArg arg);

        void Enter(TArg arg);
        void Tick(TArg arg);
        void FixedTick(TArg arg);
        void Exit(TArg arg);
    }
}