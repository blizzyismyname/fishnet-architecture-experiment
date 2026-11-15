using System;
using System.Collections.Generic;

namespace Shared.StateMachine
{
    public class StateMachine<TState> where TState : Enum
    {
        private readonly Dictionary<TState, IState> _states;

        private IState _state;
        public TState StateType { get; private set; }
        public IState CurrentState => _state;

        public bool IsCurrentStateSatisfied => _state.IsSatisfied();

        public StateMachine(
            Dictionary<TState, IState> states,
            TState initialStateType)
        {
            _states = states;

            _state = _states.GetValueOrDefault(initialStateType);
            _state.Enter();
            StateType = initialStateType;
        }

        public event Action<TState> OnStateChange;

        public void Tick()
        {
            _state.Tick();
        }

        public void FixedTick()
        {
            _state.FixedTick();
        }

        public void ChangeState(TState newState)
        {
            if (_states.TryGetValue(newState, out var state))
            {
                _state?.Exit();
                _state = state;
                StateType = newState;
                _state?.Enter();
                OnStateChange?.Invoke(newState);
            }
        }

        public void ForceSetState(TState newState)
        {
            if (_states.TryGetValue(newState, out var state))
            {
                _state = state;
                StateType = newState;
                OnStateChange?.Invoke(newState);
            }
        }

        public bool HasState(TState state)
        {
            return _states.ContainsKey(state);
        }
    }

    public class StateMachine<TState, TArg> where TState : Enum
    {
        private readonly Dictionary<TState, IState<TArg>> _states;

        private IState<TArg> _state;
        public TState StateType { get; private set; }

        public bool IsCurrentStateSatisfied(TArg arg) => _state.IsSatisfied(arg);

        public StateMachine(
            Dictionary<TState, IState<TArg>> states,
            TState initialStateType,
            TArg initialStateArg)
        {
            _states = states;

            _state = _states.GetValueOrDefault(initialStateType);
            _state.Enter(initialStateArg);
            StateType = initialStateType;
        }

        public event Action<TState> OnStateChange;

        public void Tick(TArg arg)
        {
            _state.Tick(arg);
        }

        public void FixedTick(TArg arg)
        {
            _state.FixedTick(arg);
        }

        public void ChangeState(TState newState, TArg arg)
        {
            if (_states.TryGetValue(newState, out var state))
            {
                _state?.Exit(arg);
                _state = state;
                StateType = newState;
                _state?.Enter(arg);
                OnStateChange?.Invoke(newState);
            }
        }
        
        public void ForceSetState(TState newState)
        {
            if (_states.TryGetValue(newState, out var state))
            {
                _state = state;
                StateType = newState;
                OnStateChange?.Invoke(newState);
            }
        }

        public bool HasState(TState state)
        {
            return _states.ContainsKey(state);
        }
    }
}