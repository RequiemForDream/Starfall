using Infrastructure.StateMachine.Core;
using Services.CoroutineRunner;
using Services.ServiceLocator;

namespace Infrastructure.StateMachine.GameStateMachine
{
    public class GameStateMachine : BaseStateMachine
    {
        public GameStateMachine(CoroutineRunner coroutineRunner, AllServices allServices)
        {
            AddState(typeof(BootstrapState), new BootstrapState(this, coroutineRunner, allServices));
            AddState(typeof(MenuState), new MenuState(this));
        }
    }
}