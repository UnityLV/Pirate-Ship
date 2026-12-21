using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// unscaled countdown before resuming gameplay; restores timeScale = 1 on exit
/// </summary>
public class CountDownBattleState : StateBase<string>
{
    private float timeSinseEnter;
    private float timeToStayInState = 1f;
    private TMP_Text countdownText;
    private float TimeLeft => Mathf.Max(0f, timeToStayInState - (Time.unscaledTime - timeSinseEnter));

    public CountDownBattleState() : base(true)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("CountDownEnterGameplayState OnEnter");

        countdownScreen.Enable();
        countdownScreen.TryGetComponent(out countdownText);
        timeSinseEnter = Time.unscaledTime;
    }

    public override void OnLogic()
    {
        float remaining = TimeLeft;
        if (remaining <= 0f)
        {
            if (countdownText != null)
            {
                countdownText.text = "0.0s";
            }
            fsm.StateCanExit();
            return;
        }

        if (countdownText != null)
        {
            countdownText.text = $"{remaining:0.0}s";
        }
    }

    public override void OnExit()
    {
        Debug.Log("CountDownEnterGameplayState OnExit");
        countdownScreen.Disable();
        Time.timeScale = 1;
    }
}