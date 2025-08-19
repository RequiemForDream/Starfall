using Configs;
using Services.ServiceLocator;

namespace Services.GameConfigService
{
    public interface IGameCongifService : IService
    {
        public PurchaseConfig[] PurchasesConfig { get; }
        public PurchaseViewConfig PurchaseViewConfig { get; }
    }
}