using System;
using UnityEngine;

public class UILinker : MonoBehaviour
{
    [SerializeField] private RectTransform _inGameMenu;
    [SerializeField] private RectTransform _fadeScreen;
    [SerializeField] private RectTransform _guideScreen;
    [SerializeField] private RectTransform _joystick;

    public static RectTransform InGameMenu;
    public static RectTransform FadeScreen;
    public static RectTransform GuideScreen;
    public static RectTransform Joystick;

    private void Awake()
    {
        InGameMenu = _inGameMenu;
        FadeScreen = _fadeScreen;
        GuideScreen = _guideScreen;
        Joystick = _joystick;
    }
}