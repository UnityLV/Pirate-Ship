using System;

public static class GameEventBus
{
    public static Action OnEnterGameplay;
    public static Action OnEverySecond;
    public static Action<int> OnBossButtleStarted; // boss index
    public static Action<int> OnBossKilled; // boss index
    public static Action<int> OnPlayerDamageTaken; // amount
    public static Action EnemyKilled;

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
}