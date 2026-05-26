using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.States;
using CodeBase.Logic;

namespace CodeBase.Infrastructure
{
    public class Game
    {
        public readonly GameStateMachine GameStateMachine;

        public Game(ICoroutineRunner coroutineRunner, LoadingCurtain loadingCurtain)
        {
            GameStateMachine =
                new GameStateMachine(new SceneLoader(coroutineRunner), loadingCurtain, ServicesLocator.Container, coroutineRunner);
        }
    }
}