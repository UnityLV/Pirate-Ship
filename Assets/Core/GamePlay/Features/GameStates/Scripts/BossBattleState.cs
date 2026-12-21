using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// activates spawned boss, binds its hp bar and resets boss timer when the fight actually ends
/// </summary>
public class BossBattleState : StateBase<string>
{
    private bool isPaused;

    public BossBattleState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("BossBattleState OnEnter");
        Boss boss = Boss.Current;
        if (boss == null)
        {
            return;
        }

        // Resuming the same fight after Menu/Countdown: restore UI without re-triggering start event/setup
        if (isPaused)
        {
            isPaused = false;
            if (bossHelathSlider != null) bossHelathSlider.gameObject.SetActive(true);
            if (bossStatesSlider != null) bossStatesSlider.gameObject.SetActive(true);
            return;
        }

        boss.EnableAllComponents();
        boss.LinkBossHealthToBossProgressSlider();
        Event.BossBattleStarted?.Invoke(bossSpawner.LastSpawnedBossId);
    }

    public override void OnExit()
    {
        Debug.Log("BossBattleState OnExit");
        bool fightEnded = Boss.Current == null || playerHelath == null || !playerHelath.Alive;
        isPaused = !fightEnded;
        if (fightEnded)
        {
            if (bossTimer != null) bossTimer.Reset();
            if (bossHelathSlider != null) bossHelathSlider.gameObject.SetActive(false);
            if (bossStatesSlider != null) bossStatesSlider.gameObject.SetActive(false);
        }
    }
}