using System;
using UnityEngine;

#pragma warning disable CS8601
[Serializable]
public class ShopInventoryData
{
    public ShopInventoryDataItem[] Items;
    [Serializable]
    public class ShopInventoryDataItem
    {
        public int Id;
        public Sprite Sprite;
        public int UnlockLevel;
    }
}