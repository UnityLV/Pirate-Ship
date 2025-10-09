using System;
using Ami.Extension;
using Sirenix.OdinInspector;
using UnityEngine;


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
    public Poolable sourcePrefab;
    public SoundConfig coifig;

    public void Play(Sound soundType, Vector2 position)
    {
        var soundSource = sourcePrefab.GetFromPool(position);
        // soundSource.GetComponentCached<AudioSource>().resource = coifig[soundType].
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