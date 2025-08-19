using Configs;
using Services.ResourceLoader;
using UnityEngine;

namespace Services.GameConfigService
{
    public class GameConfigService : IGameCongifService
    {
        private readonly IResourceLoader _resourceLoader;

        public  GameConfigService(IResourceLoader resourceLoader)
        {
            _resourceLoader = resourceLoader;
            LoadPurchaseViewConfig();
            LoadPurchasesConfig();
        }

        private void LoadPurchasesConfig()
        {
            PurchasesConfigHolder purchasesConfigHolder  = _resourceLoader.Load<PurchasesConfigHolder>("Configs/PurchasesConfig");
            PurchasesConfig = purchasesConfigHolder.purchases;
        }

        private void LoadPurchaseViewConfig()
        {
            PurchaseViewConfigHolder purchaseViewConfigHolder = _resourceLoader.Load<PurchaseViewConfigHolder>("Configs/PurchaseViewConfig");
            PurchaseViewConfig = purchaseViewConfigHolder.purchaseViewConfig;
        }

        public PurchaseConfig[] PurchasesConfig { get; set; }
        public PurchaseViewConfig PurchaseViewConfig { get; set; }
    }
}