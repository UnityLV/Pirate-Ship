using System;
using UnityEngine;

#pragma warning disable CS8601
[Serializable]
public class ItemsCollection
{
    public Item[] Items;
    [Serializable]
    public class Item
    {
        public int Id;
        public Sprite Sprite;
        public int UnlockLevel;
        public Stat[] Stats;
        public int Price;

        [Serializable]
        public class Stat
        {
            public int Value;
            public StatType Type;
        }
    }
}