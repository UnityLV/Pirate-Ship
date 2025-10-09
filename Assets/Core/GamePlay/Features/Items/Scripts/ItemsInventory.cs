using System;
using System.Collections.Generic;

using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu]
public class ItemsInventory : ScriptableObject
{
    public Item[] Items;
    private Dictionary<int, Item>? _fastSearchItems = null;
    
    public Item this[int id] => GetItemById(id);


    public Item GetItemById(int id)
    {
        //lazy init
        if (_fastSearchItems == null)
        {
            _fastSearchItems = new Dictionary<int, Item>();
            foreach (var item in Items)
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

    public static implicit operator Item[](ItemsInventory itemsInventory)
    {
        return itemsInventory.Items;
    }

    private void Awake()
    {
        CollectAll();
    }

    [Button]
    private void CollectAll()
    {
#if UNITY_EDITOR
        // Получаем путь до текущего ScriptableObject
        string inventoryPath = UnityEditor.AssetDatabase.GetAssetPath(this);
        string folder = System.IO.Path.GetDirectoryName(inventoryPath);

        // Ищем все объекты типа Item в этой папке
        var guids = UnityEditor.AssetDatabase.FindAssets("t:Item", new[] { folder });
        var itemsList = new List<Item>();

        foreach (var guid in guids)
        {
            string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            Item item = UnityEditor.AssetDatabase.LoadAssetAtPath<Item>(assetPath);
            if (item != null)
                itemsList.Add(item);
        }

        Items = itemsList.ToArray();
        UnityEditor.EditorUtility.SetDirty(this); // Позволяет сохранить изменения
#endif
    }


}