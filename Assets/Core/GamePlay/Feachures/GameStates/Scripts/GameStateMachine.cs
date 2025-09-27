using System;
using UnityEngine;
using UnityHFSM;

public class GameplayPauseState : StateBase<string>
{
    public GameplayPauseState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Time.timeScale = 0;
        Debug.Log("GameplayState OnEnter");

        joystickRect.gameObject.SetActive(false);
    }

    public override void OnExit()
    {
        joystickRect.gameObject.SetActive(true);
        Time.timeScale = 1;
    }
}

public class GameStateMachine : MonoBehaviour
{
    private StateMachine battle;
    private StateMachine game;

    private void Awake()
    {
        battle = new StateMachine(rememberLastState: true);
        
        battle.AddState(nameof(GameplayState), new GameplayState());
        battle.AddState(nameof(EnemyClearingBeforeBossState), new EnemyClearingBeforeBossState(battle));
        battle.AddState(nameof(BossSpawnAndArriveState), new BossSpawnAndArriveState());
        battle.AddState(nameof(BossBattleState), new BossBattleState());

        battle.AddTransition(nameof(GameplayState), nameof(EnemyClearingBeforeBossState),_ => bossTimer.isTimerEnd);
        battle.AddTransition(nameof(EnemyClearingBeforeBossState), nameof(BossSpawnAndArriveState));
        battle.AddTransition(nameof(BossSpawnAndArriveState), nameof(BossBattleState));
        battle.AddTransition(nameof(BossBattleState), nameof(GameplayState), _ => Boss.Current == null);

        game = new StateMachine();
        game.AddState(nameof(battle), battle);
        game.AddState(nameof(EnterGameGuideState), new EnterGameGuideState());
        game.AddState(nameof(MenuState), new MenuState());
        game.AddState(nameof(CountDownBattleState), new CountDownBattleState());
        game.AddState(nameof(DeadState), new DeadState());

        game.AddTransition(nameof(EnterGameGuideState), nameof(battle), t => Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended);
        game.AddTransition(nameof(battle), nameof(MenuState), t => menuButton.IsPressed && battle.HasPendingTransition == false);

        game.AddTransition(nameof(MenuState), nameof(CountDownBattleState), t => menuButton.IsPressed);
        game.AddTransition(nameof(CountDownBattleState), nameof(battle));
        game.AddTransitionFromAny(nameof(DeadState),_ => playerHelath.currentHealth <= 0);

        game.OnEnter();
    }

    private void Update()
    {
        game.OnLogic();
    }

    private void OnDisable()
    {
        game.OnExit();
    }
}