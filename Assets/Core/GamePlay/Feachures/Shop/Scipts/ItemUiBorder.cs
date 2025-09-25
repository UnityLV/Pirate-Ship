using System;
using UnityEngine;

public class ItemUiBorder : MonoBehaviour
{
    private void Awake()
    {
        ItemUi.OnClick += ShowBorder;
    }

    private void ShowBorder(int arg1, ItemUi arg2)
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