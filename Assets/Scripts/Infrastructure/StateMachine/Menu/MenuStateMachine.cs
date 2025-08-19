using Infrastructure.StateMachine.Core;
using Services.MenuUIFactory;
using Services.ServiceLocator;

namespace Infrastructure.StateMachine.Menu
{
    public class MenuStateMachine : BaseStateMachine, IService
    {
        private readonly IMenuUIFactory _menuUIFactory;

        public MenuStateMachine(IMenuUIFactory menuUIFactory)
        {
            _menuUIFactory = menuUIFactory;
            CreateStates();
        }

        private void CreateStates()
        {
            CreateLoadMenuState();
            CreateHubState();    
            CreateSkinSShopState();
        }

        private void CreateLoadMenuState()
        {
            LoadMenuState loadMenuState = new LoadMenuState(this);
            AddState(typeof(LoadMenuState), loadMenuState);
        }

        private void CreateSkinSShopState()
        {
            SkinShopState skinShopState = new SkinShopState(this, _menuUIFactory);
            AddState(typeof(SkinShopState), skinShopState);
        }

        private void CreateHubState()
        {
            HubState hubState = new HubState(this, _menuUIFactory);
            AddState(typeof(HubState), hubState);
        }
    }
}