using System.Threading.Tasks;
using Infrastructure.StateMachine.Menu;
using Menu;
using Menu.SkinShop;
using Services.ServiceLocator;
using UnityEngine;

namespace Services.MenuUIFactory
{
    public interface IMenuUIFactory : IService
    {
        Canvas MenuCanvas { get; }
        HubScreen HubScreen { get; }
        SkinShopScreen SkinShop { get; }
        GameObject MusicShop { get; }
        Task<Canvas> CreateCanvas();
        Task<HubScreen> CreateHubScreen(Transform parent, MenuStateMachine menuStateMachine);
        Task<SkinShopScreen> CreateSkinShopScreen(Transform parent, MenuStateMachine menuStateMachine);
    }
}