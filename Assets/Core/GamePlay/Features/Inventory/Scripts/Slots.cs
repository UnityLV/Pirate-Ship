using System;
using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// spawns equipped module prefabs into this transform's slot children matching userData.Equipped
/// </summary>
public class Slots : MonoBehaviour
{
    private void OnEnable()
    {
        DrawModules();
    }

    [Button]
    public void DrawModules()
    {
        if (userData.Equipped.Length > transform.childCount)
        {
            Debug.LogWarning($"There is more modules in user data than slots for them");
        }
        
        for (int i = 0; i < userData.Equipped.Length && i < transform.childCount; i++)
        {
            if (HasOldModule(i))
            {
                RemoveAt(i);
            }
            if (userData.Equipped[i] != 0)
            {
                InsertNewMoule(userData.Equipped[i], i);
            }
        }
        
  
    }
    public void InsertNewMoule(int id, int index)
    {
        var slot = GetChildAtIndex(index);
        var prefab = itemsInventory[id].Prefab;
        var instance = Instantiate(prefab, slot);
    }

    public void ClearAll()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            RemoveAt(i);
        }
    }

    public void RemoveAt(int index)
    {
        var slot = GetChildAtIndex(index);
        foreach (Transform child in slot)
        {
            Destroy(child.gameObject);
        }
    }

    public bool HasOldModule(int index)
    {
        var slot = GetChildAtIndex(index);
        return slot.childCount > 0;
    }

    private Transform GetChildAtIndex(int index)
    {
        if (index >= transform.childCount)
        {
            index = transform.childCount - 1;
            Debug.LogError($"Invalid index to insert in slot");
        }

        Transform parent = transform.GetChild(index);
        return parent;
    }
}