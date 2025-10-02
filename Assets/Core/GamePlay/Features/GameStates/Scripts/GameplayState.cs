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

        inGameMenu.gameObject.SetActive(false);

        joystickRect.gameObject.SetActive(true);
        playerHealthUi.gameObject.SetActive(true);
        menuButton.gameObject.SetActive(true);
        bossTimerUi.gameObject.SetActive(true);
        moneyText.transform.parent.gameObject.SetActive(true);

        EnableSpawners();
    }

    public override void OnExit()
    {
        Debug.Log("GameplayState OnExit");
        if (bossTimerUi != null) bossTimerUi.gameObject.SetActive(false);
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