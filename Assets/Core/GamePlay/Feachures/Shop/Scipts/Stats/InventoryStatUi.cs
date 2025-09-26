using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityHFSM;

public class InventoryStatUi : MonoBehaviour
{
    public Image[] statsRow;

    public Color activeColor;
    public Color inactiveColor;

    public void SetLevel(int level)
    {
        for (int i = 0; i < statsRow.Length; i++)
        {
            statsRow[i].color = i < level ? activeColor : inactiveColor;
        }
    }
}