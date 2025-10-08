using System;
using UnityEngine;

public class ItemUiBorder : MonoBehaviour
{
    private void Awake()
    {
        GameEventBus.OnItemContainerClick += ShowBorder;
    }

    private void ShowBorder(int arg1, ItemContainer arg2)
    {
    }

    private void HideBorder()
    {
        throw new NotImplementedException();
    }

    private void OnDisable()
    {
        HideBorder();
    }
}