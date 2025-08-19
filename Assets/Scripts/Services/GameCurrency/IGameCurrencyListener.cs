namespace Services.GameCurrency
{
    public interface IGameCurrencyListener
    {
        void OnGameCurrencyChanged(int currencyAmount);
    }
}