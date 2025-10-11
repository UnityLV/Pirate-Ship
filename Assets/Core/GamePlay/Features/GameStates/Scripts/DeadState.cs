using System;
using System.Linq;
using Core.GamePlay.Features.Tools.Scripts;
using DG.Tweening;
using UnityEngine;
using UnityHFSM;

public class DeadState : StateBase<string>
{
    private const float deadAnimationTime = 5;
    private const float deadOrtoSizeScaler = 1.5f;


    public DeadState() : base(true)
    {
    }

    public override async void OnEnter()
    {
        //You need this try catch block cause of async VOID
        try
        {
            Debug.Log("DeadState OnEnter");

            joystickRect.Disable();
            menuButton.Disable();

            await Camera.main.DOOrthoSize(Camera.main.orthographicSize * deadOrtoSizeScaler, deadAnimationTime)
                .AsyncWaitForCompletion();

            fsm.StateCanExit();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

 

    public override void OnExit()
    {
        deadScreen.retryButton.onClick.RemoveAllListeners();
        deadScreen.menuButton.onClick.RemoveAllListeners();

        Debug.Log("DeadState OnExit");
    }
}

public class DeadScreenState : StateBase<string>
{

    public DeadScreenState() : base(true)
    {
    }

    public override void OnEnter()
    {
        deadScreen.retryButton.onClick.AddListener(SceneLoader.ToGameTransition);
        deadScreen.menuButton.onClick.AddListener(SceneLoader.ToLobbyTransition);

        deadScreen.Enable();
    }

    public override void OnExit()
    {
        deadScreen.retryButton.onClick.RemoveAllListeners();
        deadScreen.menuButton.onClick.RemoveAllListeners();

        UserData.hightScore = Math.Max(UserData.hightScore, userData.coins);
        UserData.coinsAllTime += userData.coins;
        UserData.startingGold = (UserData.coinsAllTime / 10) + AchievementManager.This.definitions.Where(d => d.State.unlocked).Sum(d => d.rewardStartCoins);
        userData.coins = 0;
        Debug.Log("DeadState OnExit");
    }


}