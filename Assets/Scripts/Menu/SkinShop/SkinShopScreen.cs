using System.Collections.Generic;
using Infrastructure.StateMachine.Menu;
using Services.Factories;
using Services.SaveLoadSystem;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Menu.SkinShop
{
    public class SkinShopScreen : MonoBehaviour
    {
        [SerializeField] private Transform _purchasesParent;
        [SerializeField] private Button _closeBtn;
        
        private MenuStateMachine _menuStateMachine;
        private PurchaseFactory _purchaseFactory;
        private IDataService _dataService;

        private List<PurchasePresenter> _allServices;

        public SkinShopScreen Construct(MenuStateMachine menuStateMachine, PurchaseFactory purchaseFactory, IDataService dataService)
        {
            _dataService = dataService;
            _purchaseFactory = purchaseFactory;
            _menuStateMachine = menuStateMachine;
            return this;
        }

        private void OnDestroy()
        {
            _closeBtn.Unsubscribe(Close);
            foreach (PurchasePresenter presenter in _purchaseFactory.PurchasePresenters)
            {
                presenter.OnChangeStateBtnClick -= UpdateStateForAll;
            }
        }

        public async void Build()
        {
            _closeBtn.Subscribe(Close);
            gameObject.Deactivate();

            for (int i = 0; i < _dataService.Purchases.Count; i++)
            {
                await _purchaseFactory.Create(_purchasesParent);
                _purchaseFactory.PurchasePresenters[i].OnChangeStateBtnClick += UpdateStateForAll;
            }
        }

        private void UpdateStateForAll(PurchasePresenter sender)
        {
            foreach (PurchasePresenter presenter in _purchaseFactory.PurchasePresenters)
            {
                if (presenter != sender)
                {
                    presenter.UpdateStateFromOutside(PurchaseState.Bought);
                }
            }
        }

        private void Close()
        {
            _menuStateMachine.Enter<HubState>();
        }
    }
}