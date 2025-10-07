using Sirenix.OdinInspector;


//выстрелы энеми
//получение урона игроком
//фоновая мыузыка
//клики
//начало очистки перед боссом
//прибытие босса
//бой с боссом
//победа над боссом
//смерть игрока
//покупка в магазине
//продажа в магазине
//выбор предмета в магазине на посмотреть
//отбратный отсчёт перед игрой
//начало игры
//меню до игры
//сцена перехода закрытие
//сцена перехода открытие
//подбор монеты
//стейты боссов
//


public class SoundSystem : SerializedMonoBehaviour
{
    public SoundConfig coifig;

    public void PlaySound(Sound soundType)
    {
    }
}

public enum Sound
{
    BackgroundMusic,
    EnemyShoot,
    PlayerHit,
    PlayerDeath,

    UIClick,
    PreBossClearStart,
    BossArrival,
    BossFight,
    BossDefeat,
    BossStateChange,

    ShopPurchase,
    ShopSell,
    ShopItemSelect,
    
    GameCountdown,
    GameStart,
    
    MainMenu,
    TransitionClose,
    TransitionOpen,
    
    CoinPickup,
}