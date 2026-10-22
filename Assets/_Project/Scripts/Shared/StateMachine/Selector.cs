using System;
using System.Collections.Generic;

namespace Shared.StateMachine
{
    public class Selector<TState> where TState : Enum
    {
        private readonly StateMachine<TState> _stateMachine;
        private readonly IReadOnlyList<Transition<TState>> _transitions;

        public Selector(IReadOnlyList<Transition<TState>> transitions, StateMachine<TState> stateMachine)
        {
            _transitions = transitions ?? throw new ArgumentNullException(nameof(transitions));
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        public void SelectNextState()
        {
            if (!_stateMachine.IsCurrentStateSatisfied)
                return;

            var currentStateType = _stateMachine.StateType;
            Transition<TState>? bestTransition = null;

            foreach (var transition in _transitions)
            {
                if (!transition.From.Contains(currentStateType))
                    continue;
                
                if (!transition.IsSatisfied())
                    continue;
                
                if (!_stateMachine.HasState(transition.To))
                    continue;
                
                if (bestTransition == null || transition.Priority > bestTransition.Value.Priority)
                {
                    bestTransition = transition;
                }
            }
            
            if (bestTransition != null 
                && !EqualityComparer<TState>.Default.Equals(bestTransition.Value.To, currentStateType))
            {
                _stateMachine.ChangeState(bestTransition.Value.To);
            }
        }
    }

    public class Selector<TState, TArgument> where TState : Enum
    {
        private readonly StateMachine<TState, TArgument> _stateMachine;
        private readonly List<Transition<TState, TArgument>> _transitions;

        public Selector(List<Transition<TState, TArgument>> transitions, StateMachine<TState, TArgument> stateMachine)
        {
            _transitions = transitions;
            _stateMachine = stateMachine;
        }

        public void SelectNextState(TArgument argument)
        {
            if (!_stateMachine.IsCurrentStateSatisfied(argument))
                return;

            var currentStateType = _stateMachine.StateType;
            Transition<TState, TArgument>? bestTransition = null;

            foreach (var transition in _transitions)
            {
                if (!transition.From.Contains(currentStateType))
                    continue;
                
                if (!transition.IsSatisfied(argument))
                    continue;
                
                if (!_stateMachine.HasState(transition.To))
                    continue;
                
                if (bestTransition == null || transition.Priority > bestTransition.Value.Priority)
                {
                    bestTransition = transition;
                }
            }
            
            if (bestTransition != null 
                && !EqualityComparer<TState>.Default.Equals(bestTransition.Value.To, currentStateType))
            {
                _stateMachine.ChangeState(bestTransition.Value.To, argument);
            }
        }
    }
}