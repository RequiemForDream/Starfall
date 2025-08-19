using System;
using Utilities;

namespace Menu.SkinShop
{
    public class PurchasePresenter
    {
        public event Action<PurchasePresenter> OnChangeStateBtnClick;
        
        private readonly PurchaseView _purchaseView;
        private readonly PurchaseModel _purchaseModel;

        public PurchasePresenter(PurchaseView purchaseView, PurchaseModel purchaseModel)
        {
            _purchaseModel = purchaseModel;
            _purchaseView = purchaseView;
        }

        public void Initialize()
        {
            _purchaseView.UpdatePurchaseState(_purchaseModel.PurchaseState);
            _purchaseView.ChangeStateButton.Subscribe(UpdateData);
            _purchaseView.OnDestroyHandler += Destroy;
        }

        private void Destroy()
        {
            _purchaseView.ChangeStateButton.Unsubscribe(UpdateData);
            _purchaseView.OnDestroyHandler -= Destroy;
        }

        private void UpdateData()
        {
            if (_purchaseModel.PurchaseState == PurchaseState.Bought)
            {
                OnChangeStateBtnClick?.Invoke(this);
            }
            
            _purchaseModel.UpdateState();
            _purchaseView.UpdatePurchaseState(_purchaseModel.PurchaseState);
        }

        public void UpdateStateFromOutside(PurchaseState state)
        {
            _purchaseModel.UpdateState(state);
            _purchaseView.UpdatePurchaseState(_purchaseModel.PurchaseState);
        }
    }
}