namespace Services.GameCurrency
{
    public interface IGameCurrencyObserver
    {
        void AddListener(IGameCurrencyListener gameCurrencyListener);
        void RemoveListener(IGameCurrencyListener gameCurrencyListener);
    }
}