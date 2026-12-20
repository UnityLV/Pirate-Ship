using System;
using UnityEngine;

public class ItemUiBorder : MonoBehaviour
{
    private void Awake()
    {
        Event.OnItemClick += ShowBorder;
    }

    private void OnDestroy()
    {
        Event.OnItemClick -= ShowBorder;
    }

    private void ShowBorder(int arg1, StorageTypes arg2)
    {
    }

    private void HideBorder()
    {
    }

    private void OnDisable()
    {
        HideBorder();
    }
}