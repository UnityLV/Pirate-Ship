using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityHFSM;


//финализация стиля UI расставить красиов всё
//балансить

//расслабляющаяя музыку

//фикс что музыка после битвы с боссом не пропадает ☺
//сделать игру более rewarded и меньше снарядов, больше того то красиво собирается ☺
//колизии суши ☺

//снаряды что показыват линию по которой очень быстро полетят, как у императрицы света в террарии
//бусты что как в выживи от зомби 3д корабль компаньон что следует затобой и тоже стрелчет в энеми
//лазеры как у мун лорда

//сделать мир больше, локации, зоны где много мобов, зоны где дропаются золото ☺
//добавить новых энеми что Глеб писал

/// <summary>
/// top-level game FSM wrapping a nested battle FSM (menu, guide, countdown, death)
/// </summary>
public class GameStateMachine : MonoBehaviour
{
    private StateMachine battle;
    private StateMachine game;

    public bool enable;
    public bool enableSpawners;

    private void OnEnable()
    {
        if (enable == false) return;
        // rememberLastState lets menu/countdown resume the exact battle phase (including boss fight)
        battle = new StateMachine(rememberLastState: true);

        battle.AddState(nameof(GameplayState), new GameplayState());
        battle.AddState(nameof(EnemyClearingBeforeBossState), new EnemyClearingBeforeBossState(battle));
        battle.AddState(nameof(BossSpawnAndArriveState), new BossSpawnAndArriveState());
        battle.AddState(nameof(BossBattleState), new BossBattleState());
        battle.AddState(nameof(WinBossBattleState), new WinBossBattleState());

        battle.AddTransition(nameof(GameplayState), nameof(EnemyClearingBeforeBossState), _ => bossTimer.elapsed);
        battle.AddTransition(nameof(EnemyClearingBeforeBossState), nameof(BossSpawnAndArriveState),
            _ => enemyCollection.Count == 0);
        battle.AddTransition(nameof(BossSpawnAndArriveState), nameof(BossBattleState));
        battle.AddTransition(nameof(BossBattleState), nameof(WinBossBattleState),
            _ => Boss.Current == null && playerHelath.Alive);
        battle.AddTransition(nameof(WinBossBattleState), nameof(GameplayState));

        game = new StateMachine();

        game.AddState(nameof(InitState), new InitState());
        if (EnterGameGuideState.Showed == false)
        {
            game.AddState(nameof(EnterGameGuideState), new EnterGameGuideState());
        }

        game.AddState(nameof(battle), battle);
        game.AddState(nameof(MenuState), new MenuState());
        game.AddState(nameof(CountDownBattleState), new CountDownBattleState());
        game.AddState(nameof(DeadState), new DeadState());
        game.AddState(nameof(DeadScreenState), new DeadScreenState());

        if (EnterGameGuideState.Showed == false)
        {
            game.AddTransition(nameof(InitState), nameof(EnterGameGuideState));
            game.AddTransition(nameof(EnterGameGuideState), nameof(battle),
                t => DragAndDropListener.IsTouchEnded() || IsConfirmKeyPressed() || EnterGameGuideState.Showed);
        }
        else
        {
            game.AddTransition(nameof(InitState), nameof(battle));
        }
        game.AddTransition(nameof(battle), nameof(MenuState),
            t => IsMenuTogglePressed() && battle.HasPendingTransition == false);

        game.AddTransition(nameof(MenuState), nameof(CountDownBattleState), t => IsMenuTogglePressed());
        game.AddTransition(nameof(CountDownBattleState), nameof(battle));
        game.AddTransition(nameof(battle), nameof(DeadState),
            _ => playerHelath.CurrentHealth <= 0 && Time.timeScale > 0);
        game.AddTransition(nameof(DeadState), nameof(DeadScreenState));

        game.OnEnter();
    }

    private static bool IsConfirmKeyPressed()
    {
        var kb = Keyboard.current;
        return kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame);
    }

    private static bool IsMenuTogglePressed()
    {
        if (BossMilestoneBanner.IsModalOpen) return false;
        if (menuButton != null && menuButton.IsPressed) return true;
        if (popUp != null && popUp.gameObject.activeInHierarchy) return false;
        var ev = EventSystem.current;
        if (ev != null && ev.currentSelectedGameObject != null &&
            ev.currentSelectedGameObject.GetComponent<TMP_InputField>() != null)
        {
            return false;
        }
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Clear UI focus so Space toggles Shop/Game without double-firing Submit on a clicked button
            ev?.SetSelectedGameObject(null);
            return true;
        }
        return false;
    }

    private void Update()
    {
        game?.OnLogic();
    }

    private void OnDisable()
    {
        Debug.Log("Disable");
        game?.OnExit();
    }
}