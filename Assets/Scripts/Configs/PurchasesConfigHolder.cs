using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "PurchasesConfig", menuName = "Starfall/Create new PurchasesConfig")]
    public class PurchasesConfigHolder : ScriptableObject
    {
        public PurchaseConfig[] purchases;
    }
}