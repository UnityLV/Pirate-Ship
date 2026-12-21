using System;
using Core.GamePlay.Features.Tools.Scripts;
using DG.Tweening;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// hides HUD and zooms camera out on player death before showing the end screen
/// </summary>
public class DeadState : StateBase<string>
{
    private const float deadAnimationTime = 5;
    private const float deadOrtoSizeScaler = 1.5f;
    private Tween orthoTween;
    private bool isActive;

    public DeadState() : base(true)
    {
    }

    public override async void OnEnter()
    {
        isActive = true;
        try
        {
            Debug.Log("DeadState OnEnter");

            moveSystem.SetActive(false);
            moneyText.DisableParent();
            inputTypeButton.Disable();
            menuButton.Disable();

            Camera cam = Camera.main;
            if (cam != null)
            {
                orthoTween?.Kill();
                orthoTween = cam.DOOrthoSize(cam.orthographicSize * deadOrtoSizeScaler, deadAnimationTime);
                await orthoTween.AsyncWaitForCompletion();
            }

            if (isActive)
            {
                fsm.StateCanExit();
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    public override void OnExit()
    {
        isActive = false;
        orthoTween?.Kill();
        orthoTween = null;
        Debug.Log("DeadState OnExit");
    }
}

/// <summary>
/// commits run stats once, snapshots previous records for the summary UI, and wires retry/lobby buttons
/// </summary>
public class DeadScreenState : StateBase<string>
{
    private bool runCommitted;

    public DeadScreenState() : base(true)
    {
    }

    public override void OnEnter()
    {
        UserData.LoadProgress();

        if (!runCommitted)
        {
            runCommitted = true;

            int runCoins = Mathf.Max(0, userData.runCoinsEarned);
            int previousCoinsAllTime = UserData.coinsAllTime;
            int previousHighScore = UserData.hightScore;
            int previousStartingGold = UserData.startingGold;

            if (deadScreen != null)
            {
                deadScreen.SetRunResult(new DeadScreen.RunResultSnapshot
                {
                    runCoins = runCoins,
                    previousCoinsAllTime = previousCoinsAllTime,
                    previousHighScore = previousHighScore,
                    previousStartingGold = previousStartingGold
                });
            }

            UserData.hightScore = Math.Max(UserData.hightScore, runCoins);
            UserData.coinsAllTime += runCoins;
            UserData.runsCompleted++;
            if (bossSpawner != null && bossSpawner.CurrentLoop > UserData.bestLoop)
            {
                UserData.bestLoop = bossSpawner.CurrentLoop;
            }

            userData.coins = 0;
            UserData.SaveProgress();
        }

        deadScreen.retryButton.onClick.AddListener(SceneLoader.ToGameTransition);
        deadScreen.menuButton.onClick.AddListener(SceneLoader.ToLobbyTransition);

        deadScreen.Enable();
    }

    public override void OnExit()
    {
        deadScreen.retryButton.onClick.RemoveAllListeners();
        deadScreen.menuButton.onClick.RemoveAllListeners();
        runCommitted = false;

        Debug.Log("DeadScreenState OnExit");
    }
}