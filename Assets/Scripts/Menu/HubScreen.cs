using Infrastructure.StateMachine.Menu;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Menu
{
    public class HubScreen : MonoBehaviour
    {
        [SerializeField] private Button _showShopBtn;
        [SerializeField] private Button _playBtn;
        
        private MenuStateMachine _menuStateMachine;

        public HubScreen Construct(MenuStateMachine menuStateMachine)
        {
            _menuStateMachine = menuStateMachine;
            return this;
        }
        
        public void Build()
        {
            _showShopBtn.Subscribe(ShowShop);
            _playBtn.Subscribe(Play);
        }

        private void OnDestroy()
        {
            _showShopBtn.Unsubscribe(ShowShop);
            _playBtn.Unsubscribe(Play);
        }

        private void Play()
        {
            
        }

        private void ShowShop()
        {
            _menuStateMachine.Enter<SkinShopState>();
        }
    }
}