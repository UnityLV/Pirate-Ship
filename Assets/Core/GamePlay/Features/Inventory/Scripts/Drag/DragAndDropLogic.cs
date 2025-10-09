// UNIVERSAL STORAGE INTERFACE

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IStorage
{
    int GetItemId(int index);
    void RemoveItem(int itemId);
    void PlaceItem(int itemId, int index);
    bool TryGetIndex(int itemId, out int index);
}

// EXAMPLE: Two types of storage for demonstration
public class EquippedStorage : IStorage
{
    public int GetItemId(int index) => userData.Equipped[index];
    public void RemoveItem(int itemId) => UnEquipItem(itemId);
    public void PlaceItem(int itemId, int index) => EquipItem(itemId, index);
    public bool TryGetIndex(int itemId, out int index) => UserEquipThisItem(itemId, out index);
}

public class PurchasedStorage : IStorage
{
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
        // _storage[StorageTypes.Shop] = ... // Shop example if needed
    }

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
        Debug.Log(data);
        int draggedId = data.itemDraggedId;

        // Получаем интерфейсы для обоих хранилищ
        var fromStorage = StorageRegistry.Get(data.fromType);
        var toStorage   = StorageRegistry.Get(data.toType);

        // Определяем реальный индекс draggedId в source-хранилище
        if (!fromStorage.TryGetIndex(draggedId, out int fromIndex))
            return;

        // Получаем id предмета в целевом слоте
        int theirId = toStorage.GetItemId(data.targetIndex);

        // Удаляем draggedId из исходного хранилища
        fromStorage.RemoveItem(draggedId);
        // Если целевой предмет есть — удаляем из целевого хранилища
        if (theirId != 0) toStorage.RemoveItem(theirId);

        // Кладём draggedId на новую позицию
        toStorage.PlaceItem(draggedId, data.targetIndex);
        // Если предмет был вытеснен — кладём его обратно в source (swap)
        if (theirId != 0) fromStorage.PlaceItem(theirId, fromIndex);

    }
}
