using System;
using UnityEngine;

[CreateAssetMenu]
public class Item : ScriptableObject
{
    public int Id;
    public int UnlockLevel;
    public int Price;
    public Sprite Sprite;
    public Stat[] Stats;

    private void OnValidate()
    
    {
        // UnlockLevel = int.Parse(name[^1].ToString()) - 1;
        // Id = (int)(Stats[0].Type) + (UnlockLevel * 5);
        // Price = 50 + UnlockLevel * UnlockLevel * 100;
        // Stats[0].Value = UnlockLevel + 1;
    }

    [Serializable]
    public class Stat
    {
        public int Value;
        public StatType Type;
    }
}