using TMPro;
using UnityEngine;
using UnityHFSM;

public class CountDownBattleState : StateBase<string>
{
    private float timeSinseEnter;
    private float timeToStayInState = 1f;
    private float TimeLeft => timeToStayInState - (Time.unscaledTime - timeSinseEnter);

    public CountDownBattleState() : base(true)
    {
       
    }

    public override void OnEnter()
    {
        Debug.Log("CountDownEnterGameplayState OnEnter");

        joystickRect.gameObject.SetActive(true);
        countdownScreen.gameObject.SetActive(true);
        timeSinseEnter = Time.unscaledTime;
    }

    public override void OnLogic()
    {
        if (TimeLeft <= 0)
        {
            fsm.StateCanExit();
        }

        if (countdownScreen.TryGetComponent(out TMP_Text tmpText))
        {
            tmpText.text = $"{TimeLeft:0.0}s";
        }
    }

    public override void OnExit()
    {
        Debug.Log("CountDownEnterGameplayState OnExit");
        countdownScreen.gameObject.SetActive(false);
        Time.timeScale = 1;
    }
}