using System.Threading;
using CodeBase.Common.StateMachines;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services.PersistentProgress;

namespace CodeBase.Infrastructure.States
{
    public class ResetState : IState
    {
        private const string GameSceneName = "Game";
        
        private readonly IGameFactory _gameFactory;
        private readonly GameStateMachine _stateMachine;
        private readonly IPersistentProgressService _persistentProgressService;

        private CancellationTokenSource _cts;

        public ResetState(GameStateMachine stateMachine, IPersistentProgressService persistentProgressService)
        {
            _persistentProgressService = persistentProgressService;
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            _persistentProgressService.GameModel.CleanUp();
            _stateMachine.Enter<LoadLevelState, string>(GameSceneName);
        }

        public void Exit()
        {
        }
    }
}