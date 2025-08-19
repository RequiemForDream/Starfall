using System;
using System.Collections.Generic;
using Services.SaveLoadSystem;

namespace Services.GameCurrency
{
    public class GameCurrencyService : IGameCurrencyService
    {
        private List<IGameCurrencyListener> _listeners = new List<IGameCurrencyListener>();
        private readonly IDataService _dataService;

        public GameCurrencyService(IDataService dataService)
        {
            _dataService = dataService;
        }
        
        public bool AbleToBuy(int price, Action doSmthIfAble = null)
        {
            if (_dataService.GameCurrency >= price)
            {
                if (doSmthIfAble != null)
                {
                    _dataService.GameCurrency -= price;
                    doSmthIfAble.Invoke();
                    NotifyListeners();
                }
                
                return true;
            }
            return false;
        }

        public void Earn(int amount)
        {
            
        }

        public void AddListener(IGameCurrencyListener gameCurrencyListener)
        {
            _listeners.Add(gameCurrencyListener);
            gameCurrencyListener.OnGameCurrencyChanged(_dataService.GameCurrency);

        }

        public void RemoveListener(IGameCurrencyListener gameCurrencyListener)
        {
            _listeners.Remove(gameCurrencyListener);
        }
        
        private void NotifyListeners()
        {
            foreach (IGameCurrencyListener currencyListener in _listeners)
            {
                currencyListener.OnGameCurrencyChanged(_dataService.GameCurrency);
            }
        }
    }
}