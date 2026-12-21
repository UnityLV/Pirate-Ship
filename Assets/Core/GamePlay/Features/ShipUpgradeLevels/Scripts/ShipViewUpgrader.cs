using Core.GamePlay.Features.Tools.Scripts;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Animations;

/// <summary>
/// swaps the player's ship view prefab to match the given ship level (4+ reuse level 3 view with extra slots)
/// </summary>
public class ShipViewUpgrader : MonoBehaviour
{
    public ShipView level1View;
    public ShipView level2View;
    public ShipView level3View;


    [Button]
    public void CreateShipWithLevel(int newLevel)
    {
        var currentShip = player.GetComponentInChildren<ShipView>();
        // detach before Destroy so lookups won't see the old view until end of frame
        if (currentShip != null)
        {
            currentShip.transform.SetParent(null);
            currentShip.Disable();
            Destroy(currentShip.gameObject);
        }

        var shipView = CreateShipView(newLevel);
        shipView.transform.localPosition = Vector3.zero;
    }

    private ShipView CreateShipView(int newLevel)
    {
        ShipView prefab = newLevel switch
        {
            1 => level1View,
            2 => level2View,
            _ => level3View
        };

        if (newLevel <= 3)
        {
            return Instantiate(prefab, player);
        }

        // Stage inactive so extra slots exist before Slots.OnEnable() calls DrawModules()
        GameObject staging = new GameObject("_ShipViewStaging");
        staging.SetActive(false);
        ShipView shipView = Instantiate(prefab, staging.transform);
        EnsureSlotCount(shipView, newLevel);
        shipView.transform.SetParent(player, false);
        Destroy(staging);
        return shipView;
    }

    private static void EnsureSlotCount(ShipView shipView, int targetSlotCount)
    {
        Slots slots = shipView.GetComponentInChildren<Slots>(true);
        if (slots == null) return;

        Transform slotsRoot = slots.transform;
        int initialCount = slotsRoot.childCount;
        if (initialCount == 0 || initialCount >= targetSlotCount) return;

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        for (int i = 0; i < initialCount; i++)
        {
            float x = slotsRoot.GetChild(i).localPosition.x;
            if (x < minX) minX = x;
            if (x > maxX) maxX = x;
        }

        Transform templateSlot = slotsRoot.GetChild(initialCount - 1);
        Transform templateSlotView = null;
        foreach (ParentConstraint pc in shipView.GetComponentsInChildren<ParentConstraint>(true))
        {
            if (pc.sourceCount > 0 && pc.GetSource(0).sourceTransform == templateSlot)
            {
                templateSlotView = pc.transform;
                break;
            }
        }

        for (int i = initialCount; i < targetSlotCount; i++)
        {
            GameObject newSlotGo = Instantiate(templateSlot.gameObject, slotsRoot);
            newSlotGo.name = $"Slot_{i}";

            if (newSlotGo.TryGetComponent(out ItemInteraction interaction))
            {
                interaction.group = StorageTypes.Equipped;
                interaction.storageIndex = i;
                interaction.childrenOf = newSlotGo;
                interaction.specific = null;
            }

            if (templateSlotView != null)
            {
                GameObject newViewGo = Instantiate(templateSlotView.gameObject, templateSlotView.parent);
                newViewGo.name = $"SlotView_{i}";
                RebindConstraint(newViewGo.GetComponent<ParentConstraint>(), newSlotGo.transform);
                RebindConstraint(newViewGo.GetComponent<ScaleConstraint>(), newSlotGo.transform);
            }
        }

        int finalCount = slotsRoot.childCount;
        if (finalCount > 1 && maxX > minX)
        {
            for (int i = 0; i < finalCount; i++)
            {
                Transform slot = slotsRoot.GetChild(i);
                Vector3 pos = slot.localPosition;
                pos.x = Mathf.Lerp(minX, maxX, (float)i / (finalCount - 1));
                slot.localPosition = pos;
            }
        }
    }

    private static void RebindConstraint(IConstraint constraint, Transform source)
    {
        if (constraint == null) return;

        if (constraint.sourceCount > 0)
        {
            ConstraintSource cs = constraint.GetSource(0);
            cs.sourceTransform = source;
            cs.weight = 1f;
            constraint.SetSource(0, cs);
        }
        else
        {
            constraint.AddSource(new ConstraintSource { sourceTransform = source, weight = 1f });
        }
    }
}