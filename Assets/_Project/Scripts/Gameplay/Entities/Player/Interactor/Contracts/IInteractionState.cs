using Shared.StateMachine;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Argument-free interaction state. The two input signals carry no payload:
    /// each state interprets them for the phase it represents.
    /// </summary>
    public interface IInteractionState : IState
    {
        void OnInteractionStart();

        void OnInteractionStop();
    }
}
