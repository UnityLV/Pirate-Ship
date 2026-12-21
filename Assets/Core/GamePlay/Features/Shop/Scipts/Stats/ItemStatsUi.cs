using TMPro;
using UnityEngine;

/// <summary>
/// lists stat bonuses of the currently selected item
/// </summary>
public class ItemStatsUi : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text[] texts;

    private void OnEnable()
    {
        ClearAllTexts();
        Event.OnItemClick += OnItemClick;
        Event.ItemBought += OnItemBought;
        Event.ItemSold += OnItemSold;
    }

    private void OnDisable()
    {
        Event.OnItemClick -= OnItemClick;
        Event.ItemBought -= OnItemBought;
        Event.ItemSold -= OnItemSold;
    }

    private void OnItemClick(int itemId, StorageTypes arg2)
    {
        ShowStats(itemId);
    }

    public void ShowStats(int itemId)
    {
        if (title != null) title.text = "- Upgrade bonus -";

        var stats = Handles.GetItemStats(itemId);
        int count = stats != null ? Mathf.Min(stats.Length, texts.Length) : 0;
        for (int i = 0; i < count; i++)
        {
            var stat = stats[i];
            if (texts[i] != null)
            {
                texts[i].text = $"+{stat.Value} {Handles.FormatStatName(stat.Type)}";
            }
        }

        for (int i = count; i < texts.Length; i++)
        {
            if (texts[i] != null) texts[i].text = string.Empty;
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