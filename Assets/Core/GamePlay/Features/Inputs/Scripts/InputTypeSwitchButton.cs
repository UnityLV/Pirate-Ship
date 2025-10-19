using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class InputTypeSwitchButton : MonoBehaviour
{
    public Sprite joysticSprite;
    public Sprite directSprite;


    private void Awake()
    {
        inputTypeButton.onClick.AddListener(OnClick);
    }

    private void Start()
    {
        ApplyStateToView(moveSystem.CurrentType);
    }

    private void OnDestroy()
    {
        inputTypeButton.onClick.RemoveListener(OnClick);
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
        inputTypeButton.GetComponentInChildren<Image>().sprite = state == MoveType.Direct ? directSprite : joysticSprite;
        inputTypeButton.GetComponentInChildren<TMP_Text>().text = state == MoveType.Direct ? "Direct" : "Joystick";
    }
}