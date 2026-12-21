using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// toggles between Direct and Joystick move modes and updates the button icon/label
/// </summary>
public class InputTypeSwitchButton : MonoBehaviour
{
    public Sprite joysticSprite;
    public Sprite directSprite;


    private Image iconImage;
    private TMP_Text labelText;

    private void Awake()
    {
        if (inputTypeButton == null) return;
        inputTypeButton.onClick.AddListener(OnClick);
        // Find a child Image distinct from the Button's own background Image if present.
        var images = inputTypeButton.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].gameObject != inputTypeButton.gameObject)
            {
                iconImage = images[i];
                break;
            }
        }
        if (iconImage == null && images.Length > 0) iconImage = images[0];
        labelText = inputTypeButton.GetComponentInChildren<TMP_Text>(true);
    }

    private void Start()
    {
        ApplyStateToView(moveSystem.CurrentType);
    }

    private void OnDestroy()
    {
        if (inputTypeButton != null)
        {
            inputTypeButton.onClick.RemoveListener(OnClick);
        }
    }

    private void OnClick()
    {
        MoveType currentType = moveSystem.CurrentType;
        MoveType newType = currentType == MoveType.Direct ? MoveType.Joystick : MoveType.Direct;
        moveSystem.SwitchTo(newType);
        ApplyStateToView(newType);
    }

    private void ApplyStateToView(MoveType state)
    {
        if (iconImage != null) iconImage.sprite = state == MoveType.Direct ? directSprite : joysticSprite;
        if (labelText != null) labelText.text = state == MoveType.Direct ? "Direct" : "Joystick";
    }
}