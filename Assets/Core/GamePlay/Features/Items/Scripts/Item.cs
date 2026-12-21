using System;
using UnityEngine;

/// <summary>
/// item data asset; Id, UnlockLevel, Price and primary stat value are derived from the asset name suffix
/// </summary>
[CreateAssetMenu]
public class Item : ScriptableObject
{
    [SerializeField] public int Id;
    [SerializeField] public int UnlockLevel;
    [SerializeField] public int Price;
    [SerializeField] public ItemView Prefab;
    [SerializeField] public Sprite Icon;
    [SerializeField] public Stat[] Stats;

    // parses trailing digit (1-based) to compute UnlockLevel, Id, Price and Stats[0].Value
    private void OnValidate()
    {
        UnlockLevel = int.Parse(name[^1].ToString()) - 1;
        Id = (int)(Stats[0].Type + 1) + (UnlockLevel * 5);
        Price = 25 + UnlockLevel * 25;
        Stats[0].Value = UnlockLevel + 1;
    }

    [Serializable]
    public class Stat
    {
        public int Value;
        public StatType Type;
    }
}