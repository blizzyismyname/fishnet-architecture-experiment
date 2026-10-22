using System;
using System.Collections.Generic;

namespace Shared.StateMachine
{
    public readonly struct Transition<TState> where TState : Enum
    {
        public readonly TState To;
        public readonly HashSet<TState> From;
        public readonly Func<bool> EnterCondition;
        public readonly int Priority;

        public Transition(TState to, HashSet<TState> from, Func<bool> enterCondition, int priority)
        {
            To = to;
            From = from;
            EnterCondition = enterCondition;
            Priority = priority;
        }

        public bool IsSatisfied()
        {
            return EnterCondition();
        }
    }

    public readonly struct Transition<TState, TArg> where TState : Enum
    {
        public readonly TState To;
        public readonly HashSet<TState> From;
        public readonly Func<TArg, bool> EnterCondition;
        public readonly int Priority;

        public Transition(TState to, HashSet<TState> from, Func<TArg, bool> enterCondition, int priority)
        {
            To = to;
            From = from;
            EnterCondition = enterCondition;
            Priority = priority;
        }

        public bool IsSatisfied(TArg arg)
        {
            return EnterCondition(arg);
        }
    }
}