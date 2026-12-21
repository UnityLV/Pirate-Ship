using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows "New Stock in Shop!" under the cash counter after defeating a boss unlocks a new shop tier;
/// clears automatically once the player opens the shop menu.
/// </summary>
public class ShopNewStockNotification : MonoBehaviour
{
    [SerializeField] private TMP_Text labelText;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private string message = "New Stock in Shop!";

    private Tween fadeTween;
    private bool isVisible;

    private void Awake()
    {
        if (labelText == null) labelText = GetComponent<TMP_Text>();
        SetVisibleImmediate(false);
    }

    private void OnEnable()
    {
        Event.ShopNewStockUnlocked += OnNewStockUnlocked;
        Event.EnteringMenu += OnEnteringMenu;
    }

    private void OnDisable()
    {
        Event.ShopNewStockUnlocked -= OnNewStockUnlocked;
        Event.EnteringMenu -= OnEnteringMenu;
        fadeTween?.Kill();
        fadeTween = null;
    }

    private void OnNewStockUnlocked(int _)
    {
        if (labelText != null) labelText.text = message;
        SetVisible(true);
    }

    private void OnEnteringMenu()
    {
        if (isVisible) SetVisible(false);
    }

    private void SetVisible(bool visible)
    {
        isVisible = visible;
        fadeTween?.Kill();

        if (canvasGroup != null)
        {
            fadeTween = canvasGroup.DOFade(visible ? 1f : 0f, 0.25f)
                .SetUpdate(true)
                .SetLink(gameObject);
            return;
        }

        if (labelText != null) labelText.enabled = visible;
    }

    private void SetVisibleImmediate(bool visible)
    {
        isVisible = visible;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
        else if (labelText != null)
        {
            labelText.enabled = visible;
        }
    }
}
