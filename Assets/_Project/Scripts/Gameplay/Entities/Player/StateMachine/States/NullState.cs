using Shared.StateMachine;

namespace Gameplay.Entities.Player
{
    public class NullState : IState<ReplicateData>
    {
        public bool IsSatisfied(ReplicateData arg) => true;

        public void Enter(ReplicateData arg)
        {
        }

        public void Tick(ReplicateData arg)
        {
        }

        public void FixedTick(ReplicateData arg)
        {
        }

        public void Exit(ReplicateData arg)
        {
        }
    }
}