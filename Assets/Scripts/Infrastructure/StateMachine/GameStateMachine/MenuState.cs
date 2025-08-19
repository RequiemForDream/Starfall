using System;
using Infrastructure.StateMachine.Interfaces;
using Infrastructure.StateMachine.Menu;
using Services.SceneLoader;
using Services.ServiceLocator;
using Utilities;

namespace Infrastructure.StateMachine.GameStateMachine
{
    public class MenuState : IState
    {
        private event Action OnMenuLoaded;

        private readonly GameStateMachine _gameStateMachine;

        public MenuState(GameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        public void Enter()
        {
            ISceneLoader sceneLoader = AllServices.Container.Single<ISceneLoader>();
            OnMenuLoaded += InitScene;
            sceneLoader.Load(ScenesNames.MENU_SCENE, OnMenuLoaded);
        }

        private void InitScene()
        {
            MenuStateMachine menuStateMachine = AllServices.Container.Single<MenuStateMachine>();
            menuStateMachine.Enter<LoadMenuState>();
        }

        public void Exit()
        {
            
        }
    }
}