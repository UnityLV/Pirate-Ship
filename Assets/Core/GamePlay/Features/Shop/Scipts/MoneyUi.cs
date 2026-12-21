using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// displays userData.coins with a scale punch whenever money changes
/// </summary>
public class MoneyUi : MonoBehaviour
{
    private TMP_Text? text;

    private void OnEnable()
    {
        UpdateUi();
        Event.UserMoneyUpdated += UpdateUi;
    }

    private void OnDisable()
    {
        Event.UserMoneyUpdated -= UpdateUi;
    }

    private void UpdateUi()
    {
        text ??= GetComponentInChildren<TMP_Text>();
        text.text = $"{userData.coins}$";
        // Плавный переход от текущей анимации к новой
        text.transform.DOComplete(); // Завершает текущую анимацию
        text.transform.DOKill();     // Убивает её
        text.transform.DOPunchScale(Vector3.one * 0.7f, 0.2f, 0, 0.5f);

    }
}