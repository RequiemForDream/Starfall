using Infrastructure.StateMachine.Interfaces;
using Services.MenuUIFactory;
using Utilities;

namespace Infrastructure.StateMachine.Menu
{
    public class SkinShopState : IState
    {
        private readonly MenuStateMachine _menuStateMachine;
        private readonly IMenuUIFactory _menuUIFactory;

        public SkinShopState(MenuStateMachine menuStateMachine, IMenuUIFactory menuUIFactory)
        {
            _menuStateMachine = menuStateMachine;
            _menuUIFactory = menuUIFactory;
        }

        public void Enter()
        {
            _menuUIFactory.SkinShop.gameObject.Activate();
        }

        public void Exit()
        {
            _menuUIFactory.SkinShop.gameObject.Deactivate();
        }
    }
}