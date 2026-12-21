using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// active battle state: enables HUD, chest spawning and enemy spawners
/// </summary>
public class GameplayState : StateBase<string>
{
    public GameplayState() : base(false)
    {
    }

    public override void OnEnter()
    {
        if (!BossMilestoneBanner.IsModalOpen)
        {
            Time.timeScale = 1;
        }
        Debug.Log("GameplayState OnEnter");

        inGameMenu.Disable();

        moveSystem.SetActive(true);
        playerHealthUi.Enable();
        menuButton.Enable();
        bossTimerUi.Enable();
        moneyText.transform.parent.Enable();
        goldChestSpawn.StartSpawning();
        inputTypeButton.Enable();
        
        if (gamesStateMachine.enableSpawners)
        {
            EnableSpawners();
        }
    }

    public override void OnExit()
    {
        Debug.Log("GameplayState OnExit");
        if (bossTimerUi != null) bossTimerUi.Disable();
        goldChestSpawn.StopSpawning();
    }

    private static void EnableSpawners()
    {
        foreach (var enemySpawner in Object.FindObjectsByType<EnemySpawner>(FindObjectsInactive.Include,
                     FindObjectsSortMode.None))
        {
            enemySpawner.enabled = true;
        }
    }
}