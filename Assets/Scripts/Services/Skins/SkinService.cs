using System;
using Services.ServiceLocator;
using UnityEngine;

namespace Services.Skins
{
    public class SkinService : ISkinService, IService
    {
        public Sprite GetSkin()
        {
            throw new NullReferenceException();
        }
    }
}