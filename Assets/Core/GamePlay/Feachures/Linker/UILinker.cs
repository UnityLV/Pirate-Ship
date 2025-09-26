global using static UILinker;
using System;
using UnityEngine;
using UnityEngine.UI;

public class UILinker : MonoBehaviour
{
    [SerializeField] private RectTransform _inGameMenu;
    [SerializeField] private RectTransform _fadeScreen;
    [SerializeField] private RectTransform _guideScreen;
    [SerializeField] private RectTransform _joystick;
    [SerializeField] private RectTransform _countdownScreen;
    [SerializeField] private ButtonPressFlag _menuButton;
    [SerializeField] private PopUp _popUp;
    [SerializeField] private PlayerHealth _playerHealth;

    public static RectTransform inGameMenu;
    public static RectTransform fadeScreen;
    public static RectTransform guideScreen;
    public static RectTransform joystickRect;
    public static RectTransform countdownScreen;
    public static ButtonPressFlag menuButton;
    public static PopUp popUp;
    public static PlayerHealth playerHealth;

    private void Awake()
    {
        inGameMenu = _inGameMenu;
        fadeScreen = _fadeScreen;
        guideScreen = _guideScreen;
        joystickRect = _joystick;
        countdownScreen = _countdownScreen;
        menuButton = _menuButton;
        popUp = _popUp;
        playerHealth = _playerHealth;
    }
}