using Infrastructure.StateMachine.GameStateMachine;
using Services.CoroutineRunner;
using Services.ServiceLocator;
using UnityEngine;

namespace Infrastructure.GameBootstrap
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private CoroutineRunner _coroutineRunner;

        private GameStateMachine _gameStateMachine;

        private void Awake()
        {
            _gameStateMachine = new GameStateMachine(_coroutineRunner, AllServices.Container);
            _gameStateMachine.Enter<BootstrapState>();
        }
    }
}