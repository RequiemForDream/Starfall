using Services.GameCurrency;
using Services.ServiceLocator;
using TMPro;
using UnityEngine;

namespace Widgets
{
    public class GameCurrencyDisplay : MonoBehaviour, IGameCurrencyListener
    {
        [SerializeField] private TMP_Text _currencyView;

        private void Start()
        {
            AllServices.Container.Single<IGameCurrencyService>().AddListener(this);
        }

        private void OnDestroy()
        {
            AllServices.Container.Single<IGameCurrencyService>().RemoveListener(this);
        }

        public void OnGameCurrencyChanged(int currencyAmount)
        {
            _currencyView.text = currencyAmount.ToString();
        }
    }
}