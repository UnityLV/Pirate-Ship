using UnityEngine;
using UnityHFSM;

//главное меню, настройки в главном меню, настройки звука и качества в игре
//звуки
//партинклы
//выдача ачивок на экране смерти
//скрываем систему модулей, покупаешь корабли с заранее созданными пресетыми зарактеристик

//Глеб тут не смотри, тут сложно
public class GameStateMachine : MonoBehaviour
{
    private StateMachine battle;
    private StateMachine game;

    public bool enable;
    public bool enableSpawners;
    private void OnEnable()
    {
        if (enable == false) return;
        battle = new StateMachine(rememberLastState: true);
        
        battle.AddState(nameof(GameplayState), new GameplayState());
        battle.AddState(nameof(EnemyClearingBeforeBossState), new EnemyClearingBeforeBossState(battle));
        battle.AddState(nameof(BossSpawnAndArriveState), new BossSpawnAndArriveState());
        battle.AddState(nameof(BossBattleState), new BossBattleState());
        battle.AddState(nameof(WinBossBattleState), new WinBossBattleState());

        battle.AddTransition(nameof(GameplayState), nameof(EnemyClearingBeforeBossState),_ => bossTimer.elapsed);
        battle.AddTransition(nameof(EnemyClearingBeforeBossState), nameof(BossSpawnAndArriveState), _ => enemyCollection.Count == 0);
        battle.AddTransition(nameof(BossSpawnAndArriveState), nameof(BossBattleState));
        battle.AddTransition(nameof(BossBattleState), nameof(WinBossBattleState), _ => Boss.Current == null && playerHelath.Alive);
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

        game.AddTransition(nameof(InitState), nameof(battle));
        game.AddTransition(nameof(InitState), nameof(EnterGameGuideState));
        game.AddTransition(nameof(EnterGameGuideState), nameof(battle), t => EnterGameGuideState.IsTapOrClick() || EnterGameGuideState.Showed);
        game.AddTransition(nameof(battle), nameof(MenuState), t => menuButton.IsPressed && battle.HasPendingTransition == false);

        game.AddTransition(nameof(MenuState), nameof(CountDownBattleState), t => menuButton.IsPressed);
        game.AddTransition(nameof(CountDownBattleState), nameof(battle));
        game.AddTransition(nameof(battle),nameof(DeadState),_ => playerHelath.currentHealth <= 0);
        game.AddTransition(nameof(DeadState), nameof(DeadScreenState));

        game.OnEnter();
    }

    private void Update()
    {
        game?.OnLogic();
    }

    private void OnDisable()
    {
        game?.OnExit();
    }
}