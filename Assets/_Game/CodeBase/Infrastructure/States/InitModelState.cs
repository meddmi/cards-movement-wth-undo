using CodeBase.Common.StateMachines;
using CodeBase.Data;
using CodeBase.Infrastructure.Services.PersistentProgress;

namespace CodeBase.Infrastructure.States
{
    public class InitModelState : IState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly IPersistentProgressService _progressService;

        public InitModelState(GameStateMachine gameStateMachine, IPersistentProgressService progressService)
        {
            _gameStateMachine = gameStateMachine;
            _progressService = progressService;
        }

        public void Enter()
        {
            _progressService.GameModel = NewProgress();
            _gameStateMachine.Enter<ResetState>();
        }

        public void Exit()
        {
        }

        private GameModel NewProgress()
        {
            return new GameModel();
        }
    }
}