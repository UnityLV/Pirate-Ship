using TMPro;
using UnityEngine;

public class MoneyUi : MonoBehaviour
{
    private TMP_Text? text;

    private void OnEnable()
    {
        UpdateUi();
        GameEventBus.UserMoneyUpdated += UpdateUi;
    }

    private void OnDisable()
    {
        GameEventBus.UserMoneyUpdated -= UpdateUi;
    }

    private void UpdateUi()
    {
        text ??= GetComponentInChildren<TMP_Text>();
        text.text = $"{userData.coins}$";
    }
}