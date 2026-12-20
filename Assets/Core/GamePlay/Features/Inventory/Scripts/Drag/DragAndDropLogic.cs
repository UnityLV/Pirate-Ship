// UNIVERSAL STORAGE INTERFACE

using System.Collections.Generic;
using UnityEngine;

public interface IStorage
{
    int Length { get; }
    int GetItemId(int index);
    void RemoveItem(int itemId);
    void PlaceItem(int itemId, int index);
    bool TryGetIndex(int itemId, out int index);
}

// EXAMPLE: Two types of storage for demonstration
public class EquippedStorage : IStorage
{
    public int Length => userData.Equipped.Length;
    public int GetItemId(int index) => userData.Equipped[index];
    public void RemoveItem(int itemId) => UnEquipItem(itemId);
    public void PlaceItem(int itemId, int index) => EquipItem(itemId, index);
    public bool TryGetIndex(int itemId, out int index) => UserEquipThisItem(itemId, out index);
}

public class PurchasedStorage : IStorage
{
    public int Length => userData.Purchased.Length;
    public int GetItemId(int index) => userData.Purchased[index];
    public void RemoveItem(int itemId) => UnPurchaseItem(itemId);
    public void PlaceItem(int itemId, int index) => PurchaseItem(itemId, index);
    public bool TryGetIndex(int itemId, out int index) => UserPurchaseThisItem(itemId, out index);
}

// STORAGE REGISTRY

public static class StorageRegistry
{
    private static readonly Dictionary<StorageTypes, IStorage> _storage = new();

    static StorageRegistry()
    {
        // Регистрируем известные типы 
        _storage[StorageTypes.Equipped] = new EquippedStorage();
        _storage[StorageTypes.Purchased] = new PurchasedStorage();
    }

    public static bool TryGet(StorageTypes type, out IStorage storage) => _storage.TryGetValue(type, out storage);
    public static IStorage Get(StorageTypes type) => _storage[type];
}



// КОНТЕЙНЕР СОБЫТИЯ DRAG
public struct DragEvent
{
    public ItemInteraction from;
    public ItemInteraction to;
    public int itemDraggedId;
    public int targetIndex => to.storageIndex;
    public StorageTypes fromType => from.group;
    public StorageTypes toType => to.group;
    public DragEvent(ItemInteraction from, ItemInteraction to)
    {
        this.from = from;
        this.to = to;
        itemDraggedId = FindItem(from.group, from.storageIndex);
    }
}

// УНИВЕРСАЛЬНАЯ ЛОГИКА

public class DragAndDropLogic
{
    public static void PerformDrag(DragEvent data)
    {
        int draggedId = data.itemDraggedId;
        if (draggedId == 0)
            return;

        if (!StorageRegistry.TryGet(data.fromType, out var fromStorage) ||
            !StorageRegistry.TryGet(data.toType, out var toStorage))
            return;

        if (data.targetIndex < 0 || data.targetIndex >= toStorage.Length)
            return;

        if (!fromStorage.TryGetIndex(draggedId, out int fromIndex))
            return;

        int theirId = toStorage.GetItemId(data.targetIndex);

        int[] fromArray = data.fromType == StorageTypes.Equipped ? userData.Equipped : userData.Purchased;
        int[] toArray = data.toType == StorageTypes.Equipped ? userData.Equipped : userData.Purchased;
        fromArray[fromIndex] = theirId;
        toArray[data.targetIndex] = draggedId;
        Event.UserDataUpdated?.Invoke();
    }
}
