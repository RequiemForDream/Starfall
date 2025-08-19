using Infrastructure.StateMachine.Interfaces;
using Services.MenuUIFactory;
using Utilities;

namespace Infrastructure.StateMachine.Menu
{
    public class HubState : IState
    {
        private readonly MenuStateMachine _menuStateMachine;
        private readonly IMenuUIFactory _menuUIFactory;

        public HubState(MenuStateMachine menuStateMachine, IMenuUIFactory menuUIFactory)
        {
            _menuStateMachine = menuStateMachine;
            _menuUIFactory = menuUIFactory;
        }

        public void Enter()
        {
            _menuUIFactory.HubScreen.gameObject.Activate();
        }

        public void Exit()
        {
            _menuUIFactory.HubScreen.gameObject.Deactivate();
        }
    }
}