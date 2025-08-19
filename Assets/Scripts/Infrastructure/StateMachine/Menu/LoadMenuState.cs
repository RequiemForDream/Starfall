using Infrastructure.StateMachine.Interfaces;
using Services.MenuUIFactory;
using Services.ServiceLocator;
using UnityEngine;

namespace Infrastructure.StateMachine.Menu
{
    public class LoadMenuState : IState
    {
        private readonly MenuStateMachine _menuStateMachine;

        public LoadMenuState(MenuStateMachine menuStateMachine)
        {
            _menuStateMachine = menuStateMachine;
        }

        public void Enter()
        {
            CreateMenu();
        }

        private async void CreateMenu()
        {
            IMenuUIFactory menuUIFactory = AllServices.Container.Single<IMenuUIFactory>();
            Canvas canvas = await menuUIFactory.CreateCanvas();
            await menuUIFactory.CreateSkinShopScreen(canvas.transform, _menuStateMachine);
            await menuUIFactory.CreateHubScreen(canvas.transform, _menuStateMachine);
            _menuStateMachine.Enter<HubState>();
        }

        public void Exit()
        {
            
        }
    }
}