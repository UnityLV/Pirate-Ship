global using static UILinker;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// exposes scene UI references as globals and clears them on unload
/// </summary>
[DefaultExecutionOrder(-999)]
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
    [SerializeField] private Button _inputType;
    
    
    public static RectTransform inGameMenu;
    public static RectTransform screenFade;
    public static RectTransform guideScreen;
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
    public static Button inputTypeButton;

    private void Awake()
    {
        inGameMenu = _inGameMenu;
        screenFade = _fadeScreen;
        guideScreen = _guideScreen;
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
        inputTypeButton = _inputType;
        AutoPool.SetCanvasPoolParent(transform);
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene != gameObject.scene) return;
        inGameMenu = null;
        screenFade = null;
        guideScreen = null;
        countdownScreen = null;
        menuButton = null;
        popUp = null;
        deadScreen = null;
        playerHealthUi = null;
        bossTimerUi = null;
        bossHelathSlider = null;
        moneyText = null;
        bossStatesSlider = null;
        goldChestNavigation = null;
        redScreen = null;
        settingsButton = null;
        settings = null;
        inputTypeButton = null;
    }
}