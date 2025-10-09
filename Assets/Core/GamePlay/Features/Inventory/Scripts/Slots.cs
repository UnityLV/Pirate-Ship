using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Slots : MonoBehaviour
{
    public void DrawModules(int[] modules)
    {
        if (modules.Length > transform.childCount)
        {
            Debug.LogError($"There is more modules in user data than slots for them");
        }
        
        for (int i = 0; i < modules.Length && i < transform.childCount; i++)
        {
            if (HasModule(i))
            {
                RemoveAt(i);
            }
            if (modules[i] != 0)
            {
                Insert(modules[i], i);
            }
        }
    }
    public void Insert(int id, int index)
    {
        var slot = GetChildAtIndex(index);
        if (slot.TryGetComponent(out ItemContainer container))
        {
            container.SetData(id,ItemUiState.Available);
        }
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

    public bool HasModule(int index)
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