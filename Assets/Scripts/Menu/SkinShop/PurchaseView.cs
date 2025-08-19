using System;
using Configs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menu.SkinShop
{
    public class PurchaseView : MonoBehaviour
    {
        public event Action OnDestroyHandler;
        
        private const string SelectedText = "Selected";
        private const string SelectText = "Select";
        
        [SerializeField] private TMP_Text _buttonText;
        [SerializeField] private Image _skinView;
        [SerializeField] private TMP_Text _skinName;
        
        public Button ChangeStateButton;
        
        private PurchaseViewConfig _purchaseViewConfig;
        private int _price { get; set; }

        public PurchaseView Construct(PurchaseViewConfig purchaseViewConfig)
        {
            _purchaseViewConfig = purchaseViewConfig;
            return this;
        }

        private void OnDestroy()
        {
            OnDestroyHandler?.Invoke();
        }

        public PurchaseView SetNameView(string skinName)
        {
            _skinName.text = skinName;
            return this;
        }

        public PurchaseView SetSkinView(Sprite view)
        {
            _skinView.sprite = view;
            return this;
        }

        public PurchaseView SetPrice(int price)
        {
            _price = price;
            return this;
        }

        public void UpdatePurchaseState(PurchaseState purchaseState)
        {
            switch (purchaseState)
            {
                case PurchaseState.NotBought:
                    SetAsNonBought();
                    break;
                case PurchaseState.Bought:
                    SetAsBought();
                    break;
                case PurchaseState.Selected:
                    SetAsSelected();
                    break;
            }
        }

        private void SetAsNonBought()
        {
            _buttonText.text = $"{_price} coins";
            ChangeStateButton.image.sprite = _purchaseViewConfig.ButtonEnable;
        }

        private void SetAsBought()
        {
            _buttonText.text = SelectText;
            ChangeStateButton.image.sprite = _purchaseViewConfig.ButtonEnable;
        }

        private void SetAsSelected()
        {
            _buttonText.text = SelectedText;
            ChangeStateButton.image.sprite = _purchaseViewConfig.ButtonDisable;
        }
    }
}