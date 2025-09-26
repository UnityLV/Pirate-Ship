using System;
using TMPro;
using UnityEngine;
using UnityHFSM;

public class GameStateMachine : MonoBehaviour
{
    private StateMachine sm;

    private void Awake()
    {
        sm = new StateMachine();

        sm.AddState(nameof(GameplayState), new GameplayState());
        sm.AddState(nameof(GameplayMenuState), new GameplayMenuState(sm));
        sm.AddState(nameof(EnterGameGuideState), new EnterGameGuideState(sm));
        sm.AddState(nameof(CountDownEnterGameplayState), new CountDownEnterGameplayState(sm));
        
        sm.AddTransition(nameof(EnterGameGuideState), nameof(GameplayState), t => Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended);
        sm.AddTransition(nameof(GameplayState), nameof(GameplayMenuState), t => menuButton.IsPressed);
        
        sm.AddTransition(nameof(GameplayMenuState), nameof(CountDownEnterGameplayState), t => menuButton.IsPressed);
        sm.AddTransition(nameof(CountDownEnterGameplayState), nameof(GameplayState));


        sm.OnEnter();
    }

    private void Update()
    {
        sm.OnLogic();
    }

    private void OnDestroy()
    {
        //sm.OnExit();
    }
}

internal class EnterGameGuideState : StateBase<string>
{
    private readonly StateMachine sm;

    public EnterGameGuideState(StateMachine sm) : base(false)
    {
        this.sm = sm;
    }

    public override void OnEnter()
    {
        Debug.Log("EnterGameGuideState OnEnter");

        fadeScreen.gameObject.SetActive(true);
        guideScreen.gameObject.SetActive(true);
        inGameMenu.gameObject.SetActive(false);
        Time.timeScale = 0;
    }

    public override void OnExit()
    {
        Debug.Log("EnterGameGuideState OnExit");

        fadeScreen.gameObject.SetActive(false);
        guideScreen.gameObject.SetActive(false);
    }
}

public class GameplayState : StateBase<string>
{
    public GameplayState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Time.timeScale = 1;
        Debug.Log("GameplayState OnEnter");

        joystickRect.gameObject.SetActive(true);
        inGameMenu.gameObject.SetActive(false);
    }

    public override void OnExit()
    {
        Debug.Log("GameplayState OnExit");
        if (joystickRect == null)
        {
            return;
        }

        if (joystickRect.gameObject == null)
        {
            return;
        }

        joystickRect?.gameObject?.SetActive(false);
    }
}

public class CountDownEnterGameplayState : StateBase<string>
{
    private StateMachine sm;
    private float timeSinseEnter;
    private float timeToStayInState = 1f;
    private float TimeLeft => timeToStayInState - (Time.unscaledTime - timeSinseEnter);

    public CountDownEnterGameplayState(StateMachine sm) : base(true)
    {
        this.sm = sm;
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
            sm.StateCanExit();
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

public class GameplayMenuState : StateBase<string>
{
    private StateMachine sm;

    public GameplayMenuState(StateMachine sm) : base(false)
    {
        this.sm = sm;
    }

    public override void OnEnter()
    {
        Debug.Log("GameplayMenuState OnEnter");
        joystickRect.gameObject.SetActive(false);
        inGameMenu.gameObject.SetActive(true);
        Time.timeScale = 0;
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("GameplayMenuState OnExit");
        
        inGameMenu.gameObject.SetActive(false);
    }
}