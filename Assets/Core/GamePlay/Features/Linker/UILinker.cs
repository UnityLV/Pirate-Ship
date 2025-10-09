global using static UILinker;
using Sirenix.OdinInspector.Editor.Internal.UIToolkitIntegration;
using TMPro;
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
    [SerializeField] private DeadScreen _deadScreen;
    [SerializeField] private PlayerHealthUi _playerHealthUi;
    [SerializeField] private Transform _bossTimer;
    [SerializeField] private Slider _bossHelathSlider;
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private BossStatesSliderMarks _bossStatesSlider;
    [SerializeField] private GoldChestNavigationUI _goldChestNavigation;
    [SerializeField] private Image _screenRed;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private RectTransform _settings;
    
    
    public static RectTransform inGameMenu;
    public static RectTransform fadeScreen;
    public static RectTransform guideScreen;
    public static RectTransform joystickRect;
    public static RectTransform countdownScreen;
    public static ButtonPressFlag menuButton;
    public static PopUp popUp;
    public static DeadScreen deadScreen;
    public static PlayerHealthUi playerHealthUi;
    public static Transform bossTimerUi;
    public static Slider bossHelathSlider;
    public static TMP_Text moneyText; //use parent to disable whole money ui
    public static BossStatesSliderMarks bossStatesSlider;
    public static GoldChestNavigationUI goldChestNavigation;
    public static Image redScreen;
    public static Button settingsButton;
    public static RectTransform settings;

    private void Awake()
    {
        inGameMenu = _inGameMenu;
        fadeScreen = _fadeScreen;
        guideScreen = _guideScreen;
        joystickRect = _joystick;
        countdownScreen = _countdownScreen;
        menuButton = _menuButton;
        popUp = _popUp;
        deadScreen = _deadScreen;
        playerHealthUi = _playerHealthUi;
        bossTimerUi = _bossTimer;
        bossHelathSlider = _bossHelathSlider;
        moneyText = _moneyText;
        bossStatesSlider = _bossStatesSlider;
        goldChestNavigation = _goldChestNavigation;
        redScreen = _screenRed;
        settingsButton = _settingsButton;
        settings = _settings;
    }
}