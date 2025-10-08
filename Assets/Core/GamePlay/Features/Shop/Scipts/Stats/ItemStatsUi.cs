using TMPro;
using UnityEngine;

public class ItemStatsUi : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text[] texts;

    private void OnEnable()
    {
        ClearAllTexts();
        GameEventBus.OnItemContainerClick += OnItemClick;
        GameEventBus.ItemBought += OnItemBought;
        GameEventBus.ItemSold += OnItemSold;
    }

    private void OnDisable()
    {
        GameEventBus.OnItemContainerClick -= OnItemClick;
        GameEventBus.ItemBought -= OnItemBought;
        GameEventBus.ItemSold -= OnItemSold;
    }

    private void OnItemClick(int itemId, ItemContainer arg2)
    {
        ShowStats(itemId);
    }

    public void ShowStats(int itemId)
    {
        title.text = "Stats Bonus";

        var stats = Handles.GetItemStats(itemId);
        for (int i = 0; i < stats.Length; i++)
        {
            var stat = stats[i];
            texts[i].text = $"+{stat.Value} {stat.Type}";
        }

        for (int i = stats.Length; i < texts.Length; i++)
        {
            texts[i].text = string.Empty;
        }
    }

    private void OnItemBought(int obj)
    {
        ClearAllTexts();
    }

    private void OnItemSold()
    {
        ClearAllTexts();
    }

    private void ClearAllTexts()
    {
        title.text = string.Empty;
        foreach (TMP_Text t in texts)
        {
            t.text = string.Empty;
        }
    }
}