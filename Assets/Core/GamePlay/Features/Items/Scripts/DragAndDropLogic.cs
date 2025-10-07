using UnityEngine;

public class DragAndDropLogic
{
    public static void PerformDrag(DragEvent data)
    {
        Debug.Log(data);
        int id = data.itemDraggedId;
        int dropOn = data.indexDraggedOn;


        {
            if (UserEquipThisItem(id, out int equipIndex) && data.to == StorageTypes.Purchased)
            {
                int equipId = id;
                int purchaseId = userData.Purchased[dropOn];
                int purchaseIndex = dropOn;

                UnEquipItem(equipId);
                if (purchaseId != 0) UnPurchaseItem(purchaseId);

                PurchaseItem(equipId, purchaseIndex);
                if (purchaseId != 0) EquipItem(purchaseId, equipIndex);
                return;
            }
        }

        {
            if (UserEquipThisItem(id, out int equipIndex) && data.to == StorageTypes.Equipped)
            {
                int equipId = id;
                int purchaseId = userData.Equipped[dropOn];
                int purchaseIndex = dropOn;

                UnEquipItem(equipId);
                if (purchaseId != 0) UnEquipItem(purchaseId);

                EquipItem(equipId, purchaseIndex);
                if (purchaseId != 0) EquipItem(purchaseId, equipIndex);
                return;
            }
        }

        {
            if (UserPurchaseThisItem(id, out int purchasedIndex) && data.to == StorageTypes.Equipped)
            {
                int equipedId = userData.Equipped[dropOn];

                UnPurchaseItem(id);
                if (equipedId != 0) UnEquipItem(equipedId);
                EquipItem(id, dropOn);
                if (equipedId != 0) PurchaseItem(equipedId, purchasedIndex);
                return;
            }
        }

        {
            if (UserPurchaseThisItem(id, out int equipIndex) && data.to == StorageTypes.Purchased)
            {
                int equipId = id;
                int purchaseId = userData.Purchased[dropOn];
                int purchaseIndex = dropOn;

                UnPurchaseItem(equipId);
                if (purchaseId != 0) UnPurchaseItem(purchaseId);

                PurchaseItem(equipId, purchaseIndex);
                if (purchaseId != 0) PurchaseItem(purchaseId, equipIndex);
                return;
            }
        }
    }
}