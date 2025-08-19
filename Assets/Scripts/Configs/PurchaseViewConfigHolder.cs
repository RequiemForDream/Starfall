using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "Purchase View Config", menuName = "Starfall/Create purchase view config")]
    public class PurchaseViewConfigHolder : ScriptableObject
    {
        public PurchaseViewConfig purchaseViewConfig;
    }
}