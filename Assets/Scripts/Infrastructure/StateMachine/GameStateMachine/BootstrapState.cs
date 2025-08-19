using Infrastructure.StateMachine.Interfaces;
using Infrastructure.StateMachine.Menu;
using Services.CoroutineRunner;
using Services.Factories;
using Services.GameConfigService;
using Services.GameCurrency;
using Services.MenuUIFactory;
using Services.ResourceLoader;
using Services.SaveLoadSystem;
using Services.SceneLoader;
using Services.ServiceLocator;

namespace Infrastructure.StateMachine.GameStateMachine
{
    public class BootstrapState : IState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly CoroutineRunner _coroutineRunner;
        private readonly AllServices _allServices;

        public BootstrapState(GameStateMachine gameStateMachine, CoroutineRunner coroutineRunner, AllServices allServices)
        {
            _gameStateMachine = gameStateMachine;
            _coroutineRunner = coroutineRunner;
            _allServices = allServices;
        }

        public void Enter()
        {
            RegisterServices();
            _gameStateMachine.Enter<MenuState>();
        }

        public void Exit()
        {

        }

        private void RegisterServices()
        {
            RegisterDataService();
            RegisterGameCurrencyService();
            RegisterResourceLoaderService();
            RegisterConfigService();
            RegisterCoroutineRunner();
            RegisterPurchaseFactory();
            RegisterMenuUIFactory();
            RegisterMenuStateMachine();
            RegisterSceneLoader();
        }

        private void RegisterDataService()
        {
            _allServices.RegisterSingle<IDataService>(new DataService());
        }

        private void RegisterResourceLoaderService()
        {
            _allServices.RegisterSingle<IResourceLoader>(new ResourceLoader());
        }

        private void RegisterPurchaseFactory()
        {
            _allServices.RegisterSingle<PurchaseFactory>(
                new PurchaseFactory(_allServices.Single<IGameCongifService>(), 
                    _allServices.Single<IGameCurrencyService>(),
                _allServices.Single<IDataService>(),
                    _allServices.Single<IResourceLoader>()));
        }

        private void RegisterSceneLoader()
        {
            _allServices.RegisterSingle<ISceneLoader>(new SceneLoader(AllServices.Container.Single<ICoroutineRunner>()));
        }

        private void RegisterCoroutineRunner()
        {
            _allServices.RegisterSingle<ICoroutineRunner>(_coroutineRunner);
        }

        private void RegisterConfigService()
        {   
            _allServices.RegisterSingle<IGameCongifService>(new GameConfigService(AllServices.Container.Single<IResourceLoader>()));
        }

        private void RegisterMenuUIFactory()
        {
            _allServices.RegisterSingle<IMenuUIFactory>(new MenuUIFactory(AllServices.Container.Single<IResourceLoader>(),
                AllServices.Container.Single<PurchaseFactory>(), _allServices.Single<IDataService>()));
        }

        private void RegisterMenuStateMachine()
        {
            MenuStateMachine menuStateMachine = new MenuStateMachine(AllServices.Container.Single<IMenuUIFactory>());
            _allServices.RegisterSingle(menuStateMachine);
        }

        private void RegisterGameCurrencyService()
        {
            _allServices.RegisterSingle<IGameCurrencyService>(new GameCurrencyService(AllServices.Container.Single<IDataService>()));
        }
    }
}