global using static Linker; //во имя Глеба
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// <summary>
/// scene service locator; auto-wires static MonoBehaviour fields on Awake and clears them on unload
/// </summary>
[DefaultExecutionOrder(-1000)]
public class Linker : MonoBehaviour
{
    public static GameBounds gameBounds;//границы камеры
    public static Bounds bounds => gameBounds.bounds;
    public static Transform player;
    public static Rigidbody2D playerRB;

    public static PlayerMovement playerMovement;
    public static Func<Vector3> nextSpawnPoint;//for enemies
    public static Func<Vector3> nextFarSpawnPoint;//for gold chest
    public static SpawnPoints spawnPoints;
    public static EnemyCollection enemyCollection;//all enemies except boss

    public static PlayerShootingSystem playerShootingSystem;

    public static MoveSystem moveSystem;//for future mouse input
    public static Joystick joystick;
    public static FingerDelta fingerDelta;
    public static InputTypeSwitchButton inputTypeSwitchButton;

    public static BossSpawner bossSpawner;
    public static BossTimerTracker bossTimer;//calculate when spawn boss

    public static ItemsInventory itemsInventory;//all items DB
    public static UserData userData;
    public static PlayerHealth playerHelath;
    public static HeartPositionTarget healAnimation;

    public static CoinMagnet coinMagnet;
    public static GoldChestSpawnSystem goldChestSpawn;
    public static CameraShake cameraShake;
    public static DirectCameraMovement directCamera;
    public static JoysticCameraMovement joysticCamera;
    public static Vector3 cameraMoveDelta;
    
    public static PlayerCanonLevelsSystem playerCanonLevelSystem;//levels of damage
    public static GameStateMachine gamesStateMachine;
    public static InventoryStatsUI inventoryStatsUi;
    public static PlayerFocus playerFocus;//focus on player in menu
    public static NewAchievementsTracker newAchievementsTracker;//to show in the end
    public static ShipViewUpgrader shipViewSpawner;//to show in the end

    public ItemsInventory ItemsInventory;
    public UserData UserData;
    private Scene _scene;

    private void Awake()
    {
        _scene = gameObject.scene;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        itemsInventory = ItemsInventory;
        userData = UserData;
        InitFields();
        if (enemyCollection == null)
        {
            Debug.Log("enemyCollection is null, linking error");
        }
    }

    private void InitFields()
    {
        // Получаем все статические поля в этом классе
        FieldInfo[] fields = typeof(Linker).GetFields(BindingFlags.Public | BindingFlags.Static);

        foreach (FieldInfo field in fields)
        {
            // Проверяем, является ли поле статическим, и его тип наследует MonoBehaviour
            // (или является MonoBehaviour, который сам наследует Component)
            if (field.IsStatic && typeof(MonoBehaviour).IsAssignableFrom(field.FieldType))
            {
                // Ищем компонент этого типа на сцене
                Object component = FindAnyObjectByType(field.FieldType, FindObjectsInactive.Include);

                // Если компонент найден, присваиваем его полю
                if (component != null)
                {
                    field.SetValue(null, component);
                    // Debug.Log($"Linker: Найдено и присвоено статическое поле: {field.Name} ({field.FieldType.Name})");
                }
                else
                {
                    // !!! ВАЖНО: Если компонент критически важен, можно бросить ошибку.
                    Debug.LogError(
                        $"Linker: Критическое статическое поле {field.Name} типа {field.FieldType.Name} не найдено на сцене!");
                }

                // else: Поле уже было присвоено вручную (например, в Awake)
            }
        }

        if (player == null) player = FindAnyObjectByType<Player>().transform;
        if (playerRB == null) playerRB = FindAnyObjectByType<Player>().GetComponent<Rigidbody2D>();
    }

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene unloadedScene)
    {
        if (unloadedScene != _scene)
        {
            return;
        }

        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        AutoPool.Dispose();

        FieldInfo[] fields = typeof(Linker).GetFields(BindingFlags.Public | BindingFlags.Static);

        foreach (FieldInfo field in fields)
        {
            field.SetValue(null, null);
        }

        Debug.Log("Disposed");
        if (enemyCollection != null)
        {
            Debug.LogError($"Clean up has not occur");
        }
    }
}