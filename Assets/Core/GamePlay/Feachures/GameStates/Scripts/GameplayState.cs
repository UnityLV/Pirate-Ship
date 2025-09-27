using UnityEngine;
using UnityHFSM;

public class GameplayState : StateBase<string>
{
    public GameplayState() : base(false)
    {
    }
    public override void OnEnter()
    {
        Time.timeScale = 1;
        Debug.Log("GameplayState OnEnter");

        playerHelath.gameObject.SetActive(true);
        inGameMenu.gameObject.SetActive(false);
        menuButton.gameObject.SetActive(true);

        EnableSpawners();
    }

    public override void OnExit()
    {
        Debug.Log("GameplayState OnExit");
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