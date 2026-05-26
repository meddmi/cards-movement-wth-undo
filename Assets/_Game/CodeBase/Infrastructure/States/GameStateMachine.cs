using System;
using System.Collections.Generic;
using CodeBase.Common.StateMachines;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Infrastructure.Services.StaticData;
using CodeBase.Logic;

namespace CodeBase.Infrastructure.States
{
    public class GameStateMachine : StateMachine
    {
        public GameStateMachine(
            SceneLoader sceneLoader,
            LoadingCurtain curtain,
            ServicesLocator servicesLocator,
            ICoroutineRunner coroutineRunner)
        {
            BootstrapState bootstrapState = new BootstrapState(this, sceneLoader, servicesLocator, coroutineRunner);
            IGameFactory gameFactory = servicesLocator.Single<IGameFactory>();
            IPersistentProgressService persistentProgressService = servicesLocator.Single<IPersistentProgressService>();
            IStaticDataService staticDataService = servicesLocator.Single<IStaticDataService>();

            States = new Dictionary<Type, IExitableState>
            {
                [typeof(BootstrapState)] = bootstrapState,
                [typeof(InitModelState)] = new InitModelState(this, persistentProgressService),
                [typeof(ResetState)] = new ResetState(this, persistentProgressService),
                [typeof(LoadLevelState)] = new LoadLevelState(this, sceneLoader, curtain, gameFactory),
                [typeof(GameLoopState)] = new GameLoopState()
            };
        }
    }
}