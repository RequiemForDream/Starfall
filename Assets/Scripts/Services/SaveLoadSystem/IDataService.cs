using System.Collections.Generic;
using Menu.SkinShop;
using Services.ServiceLocator;

namespace Services.SaveLoadSystem
{
    public interface IDataService : IService
    {
        int GameCurrency { get; set; }
        List<PurchaseState> Purchases { get; }
        void UpdatePurchaseData(int index, PurchaseState value);
    }
}