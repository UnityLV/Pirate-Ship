using System;
using UnityEngine.SceneManagement;

public static class Event
{
    public static Action EnterGame;
    public static Action EverySecond;
    public static Action<Scene> BeforeSceneUnload;
    
    public static Action BossArriving;
    public static Action BossStageChanges;
    public static Action<int> BossBattleStarted; // boss index
    public static Action<int> BossKilled; // boss index
    public static Action<int> LoopCompleted; // completed loop number (1-based)
    public static Action BossFakeOutEnding; // Boss 3 -> Boss 3.1 fake-out transition
    public static Action<int> ShopNewStockUnlocked; // new BossProgressionLevel
    public static Action<AchievementDefinition> AchievementUnlocked;
    
    public static Action<int> PlayerDamageTaken; // amount
    public static Action EnemyKilled;
    public static Action PlayerDead;

    public static Action UserDataUpdated;
    public static Action UserMoneyUpdated;

    public static Action<int> ItemBuyAsk;
    public static Action<int> ItemBought;
    
    public static Action<int> SellOfferAsk;
    public static Action ItemSold;
    
    public static Action<ItemInteraction> BeginDrag;
    public static Action<int, StorageTypes> OnItemClick;//id
    public static Action OnItemClickUp;//id
    public static Action PlayerChangeDirection;
    public static Action DragDrop;
    public static Action ShipUpgradeAsk;
    public static Action ShipUpgraded;
    public static Action ExitedGuide;
    public static Action ExitingMenu;
    public static Action EnteringMenu;
}