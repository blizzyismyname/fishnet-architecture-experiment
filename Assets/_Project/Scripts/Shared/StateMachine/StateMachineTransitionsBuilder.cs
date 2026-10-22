using System;
using System.Collections.Generic;

namespace Shared.StateMachine
{
    public class StateMachineTransitionBuilder<TState> where TState : Enum
    {
        private readonly List<Transition<TState>> _transitions = new();

        public void Register(TState to, HashSet<TState> from, Func<bool> condition, int priority)
        {
            _transitions.Add(new Transition<TState>(
                to,
                from,
                condition,
                priority
            ));
        }

        public List<Transition<TState>> Build()
        {
            return _transitions;
        }
    }

    public class TransitionBuilder<TState, TArg> where TState : Enum
    {
        private readonly List<Transition<TState, TArg>> _transitions = new();

        public void Register(TState to, HashSet<TState> from, Func<TArg, bool> condition, int priority)
        {
            _transitions.Add(new Transition<TState, TArg>(
                to,
                from,
                condition,
                priority
            ));
        }

        public List<Transition<TState, TArg>> Build()
        {
            return _transitions;
        }
    }
}