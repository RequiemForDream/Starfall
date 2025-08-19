using System;
using Services.ServiceLocator;

namespace Services.SceneLoader
{
    public interface ISceneLoader : IService
    {
        void Load(string name, Action onLoaded = null);
    }
}