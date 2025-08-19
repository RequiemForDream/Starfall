using System.Collections;
using Services.ServiceLocator;
using UnityEngine;

namespace Services.CoroutineRunner
{
    public interface ICoroutineRunner : IService
    {
        Coroutine StartNewCoroutine(IEnumerator coroutine);
        void StopCoroutine(Coroutine coroutine);
    }
}