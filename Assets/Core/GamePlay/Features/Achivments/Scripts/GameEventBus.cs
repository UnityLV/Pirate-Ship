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
    
    public static Action<int> SelectedEquippedItem;//item index
    public static Action<int> SellOfferAsk;
    public static Action ItemSold;
    
    public static Action<DragElement> BeginDrag;
    public static Action<int, ItemContainer> OnItemContainerClick;//id
    public static Action PlayerChangeDirection;
    public static Action DragDrop;
}