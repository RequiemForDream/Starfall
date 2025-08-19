using System.Collections;
using UnityEngine;

namespace Services.CoroutineRunner
{
    public sealed class CoroutineRunner : MonoBehaviour, ICoroutineRunner
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        public Coroutine StartNewCoroutine(IEnumerator corutine)
        {
            return StartCoroutine(corutine);
        }

        public void StorRoutine(Coroutine coroutine)
        {
            StopCoroutine(coroutine);
        }
    }
}