using System;

namespace HacHo
{
    [Serializable]
    public class ShopItemDef
    {
        public string id;
        public string displayName;
        public string description;
        public bool sold = true;
        public int price;
        public int maxCarry;
    }
}
