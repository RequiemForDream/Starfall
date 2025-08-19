using System;
using System.Collections.Generic;
using Menu.SkinShop;

namespace Services.SaveLoadSystem
{
    [Serializable]
    public class PlayerData
    {
        public int GameCurrency;
        public List<PurchaseState> Purchases = new List<PurchaseState>();

        public PlayerData(int gameCurrency, List<PurchaseState> purchase)
        {
            GameCurrency = gameCurrency;
            Purchases = purchase;
        }
    }
}