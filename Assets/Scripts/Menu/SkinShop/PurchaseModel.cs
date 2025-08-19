using Configs;
using Services.GameCurrency;
using Services.SaveLoadSystem;
using UnityEngine.UI;

namespace Menu.SkinShop
{
    public class PurchaseModel
    {
        private readonly IGameCurrencyService _gameCurrencyService;
        private readonly IDataService _dataService;
        private readonly int _purchaseIndex;

        public readonly PurchaseConfig PurchaseConfig;
        public PurchaseState PurchaseState { get; private set; }

        public PurchaseModel(IGameCurrencyService gameCurrencyService, IDataService dataService, int purchaseIndex, PurchaseConfig purchaseConfig,
            PurchaseState purchaseState)
        {
            _gameCurrencyService = gameCurrencyService;
            _dataService = dataService;
            _purchaseIndex = purchaseIndex;
            PurchaseConfig = purchaseConfig;
            PurchaseState = purchaseState;
        }

        public void UpdateState()
        {
            if (PurchaseState == PurchaseState.Bought)
            {
                Select();
            }
            
            if (PurchaseState == PurchaseState.NotBought)
            {
                _gameCurrencyService.AbleToBuy(PurchaseConfig.Price, Buy);
            }
        }

        public void UpdateState(PurchaseState state)
        {
            if (PurchaseState == PurchaseState.Selected)
            {
                PurchaseState = state;
                _dataService.UpdatePurchaseData(_purchaseIndex, PurchaseState);
            }
        }

        private void Select()
        {
            PurchaseState = PurchaseState.Selected;
            _dataService.UpdatePurchaseData(_purchaseIndex, PurchaseState);
        }

        private void Buy()
        {
            PurchaseState = PurchaseState.Bought;
            _dataService.UpdatePurchaseData(_purchaseIndex, PurchaseState);
        }
    }
}