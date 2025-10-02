using System;
using DG.Tweening;
using UnityEngine;
using UnityHFSM;

public class DeadState : StateBase<string>
{
    private const float deadAnimationTime = 3;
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

            joystickRect.gameObject.SetActive(false);
            menuButton.gameObject.SetActive(false);

            await Camera.main.DOOrthoSize(Camera.main.orthographicSize * deadOrtoSizeScaler, deadAnimationTime)
                .AsyncWaitForCompletion();

            fsm.StateCanExit();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    public override void OnLogic()
    {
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

        deadScreen.gameObject.SetActive(true);
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        deadScreen.retryButton.onClick.RemoveAllListeners();
        deadScreen.menuButton.onClick.RemoveAllListeners();

        UserData.hightScore = Math.Max(UserData.hightScore, userData.coins);
        UserData.coinsAllTime += userData.coins;
        UserData.startingGold = UserData.coinsAllTime / 10;
        userData.coins = 0;
        Debug.Log("DeadState OnExit");
    }


}