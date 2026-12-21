using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// discrete pip bar for one stat with active, inactive and highlight colors
/// </summary>
public class InventoryStatUi : MonoBehaviour
{
    public Image[] statsRow;

    public Color activeColor;
    public Color inactiveColor;
    public Color highlightColor;

    public void SetLevel(int level)
    {
        for (int i = 0; i < statsRow.Length; i++)
        {
            statsRow[i].color = i < level ? activeColor : inactiveColor;
        }

    }
    
 
    
    public void AddHighlightLevel(int from, int length)
    {
        int start = Mathf.Max(0, from);
        int end = Mathf.Min(statsRow.Length, from + length);
        for (int i = start; i < end; i++)
        {
            statsRow[i].color = highlightColor;
        }
    }
}