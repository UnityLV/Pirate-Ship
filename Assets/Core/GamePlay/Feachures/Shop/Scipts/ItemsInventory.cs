using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu]
public class ItemsInventory : ScriptableObject
{
    [FormerlySerializedAs("Data")] public ItemsCollection collection;

    private Dictionary<int, ItemsCollection.Item>? _fastSearchItems = null;
    
    public ItemsCollection.Item this[int id] => GetItemById(id);

    public ItemsCollection.Item GetItemById(int id)
    {
        //lazy init
        if (_fastSearchItems == null)
        {
            _fastSearchItems = new Dictionary<int, ItemsCollection.Item>();
            foreach (var item in collection.Items)
            {
                _fastSearchItems[item.Id] = item;
            }
        }

        if (_fastSearchItems.TryGetValue(id, out var result))
        {
            return result;
        }

        throw new Exception($"Item with id {id} not found in shop inventory");
    }

    public static implicit operator ItemsCollection(ItemsInventory itemsInventory)
    {
        return itemsInventory.collection;
    }

    [Button]
    private void SetIdAuto()
    {
        for (int i = 0; i < collection.Items.Length; i++)
        {
            collection.Items[i].Id = i + 1;
        }
    }
}