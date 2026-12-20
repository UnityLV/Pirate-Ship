using System;
using Core.GamePlay.Features.Tools.Scripts;
using DG.Tweening;
using UnityEngine;
using UnityHFSM;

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
        userData.coins = 0;
        Debug.Log("DeadState OnExit");
    }


}