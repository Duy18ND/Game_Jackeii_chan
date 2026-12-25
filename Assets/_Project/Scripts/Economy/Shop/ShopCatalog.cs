using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "ShopCatalog", menuName = "HacHo/Config/Shop Catalog")]
    public class ShopCatalog : ScriptableObject
    {
        public ShopSettings settings = new ShopSettings();
    }
}
