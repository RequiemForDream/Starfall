using System;
using Services.ServiceLocator;

namespace Services.GameCurrency
{
    public interface IGameCurrencyService : IGameCurrencyObserver, IService
    {
        bool AbleToBuy(int price, Action doSmthIfAble = null);
        void Earn(int amount);
    }
}