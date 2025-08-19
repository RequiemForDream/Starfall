using System.Threading.Tasks;
using Infrastructure.StateMachine.Menu;
using Menu;
using Menu.SkinShop;
using Services.Factories;
using Services.ResourceLoader;
using Services.SaveLoadSystem;
using UnityEngine;

namespace Services.MenuUIFactory
{
    public class MenuUIFactory : IMenuUIFactory
    {
        public Canvas MenuCanvas { get; private set; }

        public HubScreen HubScreen { get; private set; }
        public SkinShopScreen SkinShop { get; private set; }

        public GameObject MusicShop { get; private set; }

        private readonly IResourceLoader _resourceLoader;
        private readonly PurchaseFactory _purchaseFactory;
        private readonly IDataService _dataService;

        public MenuUIFactory(IResourceLoader resourceLoader, PurchaseFactory purchaseFactory, IDataService dataService)
        {
            _resourceLoader = resourceLoader;
            _purchaseFactory = purchaseFactory;
            _dataService = dataService;
        }

        public async Task<Canvas> CreateCanvas()
        {
            Canvas canvasObject = await _resourceLoader.LoadAsync<Canvas>(AssetPath.CANVAS);
            Canvas canvasInstance = Object.Instantiate(canvasObject);
            MenuCanvas = canvasInstance;
            return MenuCanvas;
        }

        public async Task<HubScreen> CreateHubScreen(Transform parent, MenuStateMachine menuStateMachine)
        {
            HubScreen hubScreen = await _resourceLoader.LoadAsync<HubScreen>(AssetPath.HUB_SCREEN);
            HubScreen screenInstance = Object.Instantiate(hubScreen, parent);
            HubScreen = screenInstance;
            HubScreen.Construct(menuStateMachine).Build();
            return HubScreen;
        }

        public async Task<SkinShopScreen> CreateSkinShopScreen(Transform parent, MenuStateMachine menuStateMachine)
        {
            SkinShopScreen skinShopScreen = await _resourceLoader.LoadAsync<SkinShopScreen>(AssetPath.SKIN_SHOP_SCREEN);
            SkinShopScreen screenInstance = Object.Instantiate(skinShopScreen, parent);
            SkinShop = screenInstance;
            SkinShop.Construct(menuStateMachine, _purchaseFactory, _dataService).Build();
            return SkinShop;
        }
    }
}