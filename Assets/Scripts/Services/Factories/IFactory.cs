using System.Threading.Tasks;
using Menu.SkinShop;
using UnityEngine;

namespace Services.Factories
{
    public interface IFactory
    {
        Task<PurchasePresenter> Create(Transform parent);
    }
}