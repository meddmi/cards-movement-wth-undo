using System;
using CodeBase.Infrastructure.Services;

namespace CodeBase.Common.StateMachines
{
    public interface IStateMachine : IService, IDisposable
    {
        void Enter<TState>() where TState : class, IState;
        void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>;
    }
}