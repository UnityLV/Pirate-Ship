using System;
using TMPro;
using UnityEngine;

public class MoneyUi : MonoBehaviour
{
    private TMP_Text? text;

    private void OnEnable()
    {
        UpdateUi();
        userData.Updated += UpdateUi;
    }

    private void OnDisable()
    {
        userData.Updated -= UpdateUi;
    }

    private void UpdateUi()
    {
        text ??= GetComponentInChildren<TMP_Text>();
        text.text = $"{userData.coins}$";
    }
}