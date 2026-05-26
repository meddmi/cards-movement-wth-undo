using CodeBase.Common.StateMachines;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.AssetsManagement;
using CodeBase.Infrastructure.Services.Inputs;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Infrastructure.Services.StaticData;

namespace CodeBase.Infrastructure.States
{
    public class BootstrapState : IState
    {
        private const string Initial = "Initial";
        
        private readonly SceneLoader _sceneLoader;
        private readonly ServicesLocator _servicesLocator;
        private readonly GameStateMachine _stateMachine;

        public BootstrapState(GameStateMachine stateMachine, SceneLoader sceneLoader, ServicesLocator servicesLocator,
            ICoroutineRunner coroutineRunner)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _servicesLocator = servicesLocator;

            RegisterServices(coroutineRunner);
        }

        public void Enter()
        {
            _sceneLoader.Load(Initial, EnterLoadLevel);
        }

        public void Exit()
        {
        }

        private void EnterLoadLevel()
        {
            _stateMachine.Enter<InitModelState>();
        }

        private void RegisterServices(ICoroutineRunner coroutineRunner)
        {
            _servicesLocator.RegisterSingle(coroutineRunner);
            StandaloneInputService inputService = new StandaloneInputService();
            _servicesLocator.RegisterSingle<IInputService>(inputService);
            RegisterStaticDataService();

            _servicesLocator.RegisterSingle<IStateMachine>(_stateMachine);
            
            RegisterAssetProvider();

            PersistentProgressService persistentProgressService = new PersistentProgressService();
            _servicesLocator.RegisterSingle<IPersistentProgressService>(persistentProgressService);

            GameFactory gameFactory = new GameFactory(persistentProgressService, 
                _servicesLocator.Single<IAssetsProvider>(), 
                _servicesLocator.Single<IStaticDataService>());
            _servicesLocator.RegisterSingle<IGameFactory>(gameFactory);
        }

        private void RegisterAssetProvider()
        {
            _servicesLocator.RegisterSingle<IAssetsProvider>(new AssetsProvider());
        }

        private void RegisterStaticDataService()
        {
            IStaticDataService staticDataService = new StaticDataService();
            staticDataService.LoadData();
            _servicesLocator.RegisterSingle(staticDataService);
        }
    }
}