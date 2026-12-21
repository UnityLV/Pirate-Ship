using System;
using UnityEngine;

/// <summary>
/// item data asset supporting multi-stat bonuses and authored pricing/unlock tiers
/// </summary>
[CreateAssetMenu]
public class Item : ScriptableObject
{
    [SerializeField] public int Id;
    [SerializeField] public string DisplayName;
    [SerializeField] public int UnlockLevel;
    [SerializeField] public int Price;
    [SerializeField] public ItemView Prefab;
    [SerializeField] public Sprite Icon;
    [SerializeField] public Stat[] Stats;

    [Serializable]
    public class Stat
    {
        public int Value;
        public StatType Type;
    }
}