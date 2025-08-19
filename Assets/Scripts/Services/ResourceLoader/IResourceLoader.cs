using System.Threading.Tasks;
using Services.ServiceLocator;
using UnityEngine;

namespace Services.ResourceLoader
{
    public interface IResourceLoader : IService
    {
        Task<T> LoadAsync<T>(string assetPath) where T : Object;
        T Load<T>(string assetPath) where T : Object;
    }
}