using TMPro;
using UnityEngine;

public class MoneyUi : MonoBehaviour
{
    private TMP_Text? text;

    private void OnEnable()
    {
        UpdateUi();
        userData.MoneyUpdated += UpdateUi;
    }

    private void OnDisable()
    {
        userData.MoneyUpdated -= UpdateUi;
    }

    private void UpdateUi()
    {
        text ??= GetComponentInChildren<TMP_Text>();
        text.text = $"{userData.coins}$";
    }
}