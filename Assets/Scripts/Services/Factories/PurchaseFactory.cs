using System.Collections.Generic;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Menu.SkinShop;
using Services.GameConfigService;
using Services.GameCurrency;
using Services.MenuUIFactory;
using Services.ResourceLoader;
using Services.SaveLoadSystem;
using Services.ServiceLocator;
using UnityEngine;

namespace Services.Factories
{
    public class PurchaseFactory : IFactory, IService
    {
        private readonly IDataService _dataService;
        private readonly IResourceLoader _resourceLoader;
        private readonly IGameCongifService _gameCongifService;
        private readonly IGameCurrencyService _gameCurrencyService;

        private int _purchaseIndex = 0;

        public IReadOnlyList<PurchasePresenter> PurchasePresenters => _purchasePresenters;
        private readonly List<PurchasePresenter> _purchasePresenters = new List<PurchasePresenter>();

        public PurchaseFactory(IGameCongifService gameCongifService, IGameCurrencyService gameCurrencyService,
            IDataService dataService, IResourceLoader resourceLoader)
        {
            _gameCurrencyService = gameCurrencyService;
            _gameCongifService = gameCongifService;
            _dataService = dataService;
            _resourceLoader = resourceLoader;
        }
        
        public async Task<PurchasePresenter> Create(Transform parent)
        {
            PurchaseView purchaseView = await CreateView(parent);
            PurchaseModel purchaseModel = CreateModel();
            PurchasePresenter presenter = new PurchasePresenter(purchaseView, purchaseModel);
            presenter.Initialize();
            _purchasePresenters.Add(presenter);
            _purchaseIndex++;
            return presenter;    
        }

        private PurchaseModel CreateModel()
        {
            return new PurchaseModel(_gameCurrencyService, _dataService, _purchaseIndex, _gameCongifService.PurchasesConfig[_purchaseIndex], 
                _dataService.Purchases[_purchaseIndex]);
        }
        
        private async Task<PurchaseView> CreateView(Transform parent)
        {
            PurchaseView purchaseView = await _resourceLoader.LoadAsync<PurchaseView>(AssetPath.PURCHASE_VIEW);
            PurchaseView purchaseViewInstance = Object.Instantiate(purchaseView, parent);
            purchaseViewInstance
                .Construct(_gameCongifService.PurchaseViewConfig)
                .SetNameView(_gameCongifService.PurchasesConfig[_purchaseIndex].Name)
                .SetSkinView(_gameCongifService.PurchasesConfig[_purchaseIndex].View)
                .SetPrice(_gameCongifService.PurchasesConfig[_purchaseIndex].Price);
            return purchaseViewInstance;
        }
    }
}