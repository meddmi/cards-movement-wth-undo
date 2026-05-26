using System;
using System.Collections.Generic;

namespace CodeBase.Common.StateMachines
{
    public abstract class StateMachine : IStateMachine
    {
        protected Dictionary<Type, IExitableState> States;
        protected IExitableState ActiveState;
        
        public void Enter<TState>() where TState : class, IState
        {
            IState state = ChangeState<TState>();
            state.Enter();
        }

        public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>
        {
            IPayloadedState<TPayload> state = ChangeState<TState>();
            state.Enter(payload);
        }

        private TState ChangeState<TState>() where TState : class, IExitableState
        {
            ActiveState?.Exit();
            TState state = GetState<TState>();
            ActiveState = state;
            return state;
        }

        private TState GetState<TState>() where TState : class, IExitableState
        {
            return States[typeof(TState)] as TState;
        }

        public void Dispose()
        {
            foreach (IExitableState state in States.Values)
            {
                state.Exit();
            }
            States.Clear();
        }
    }
}