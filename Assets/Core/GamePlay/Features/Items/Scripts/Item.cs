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
        Stats[0].Value = UnlockLevel + 1;
    }

    [Serializable]
    public class Stat
    {
        public int Value;
        public StatType Type;
    }
}