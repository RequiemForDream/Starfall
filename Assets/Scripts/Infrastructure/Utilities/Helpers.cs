using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Utilities
{
    public static class Helpers
    {
        public static void Subscribe(this Button button, UnityAction action)
        {
            button.onClick.AddListener(action);
        }

        public static void Unsubscribe(this Button button, UnityAction unityAction)
        {
            button.onClick.RemoveListener(unityAction);
        }

        public static void Activate(this GameObject gameObject)
        {
            gameObject.SetActive(true);
        }

        public static void Deactivate(this GameObject gameObject)
        {
            gameObject.SetActive(false);
        }

        public static void Destroy(this GameObject gameObject)
        {
            Object.Destroy(gameObject);
        }
    }
}