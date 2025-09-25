using System;
using UnityEngine;
using UnityHFSM;

public class GameStateMachine : MonoBehaviour
{
    private StateMachine sm;
    private void Awake()
    {
        sm = new StateMachine();
        
        sm.AddState(nameof(EnterGameGuideState), new EnterGameGuideState(sm));
        sm.AddState(nameof(GameplayState), new GameplayState());
        sm.AddTransition(nameof(EnterGameGuideState), nameof(GameplayState), t => Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended);
    
        sm.OnEnter();
        
    }

    private void Update()
    {
        sm.OnLogic();
    }

    private void OnDestroy()
    {
        sm.OnExit();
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
    }
    
    public override void OnExit()
    {
        Debug.Log("EnterGameGuideState OnExit");
    }
    
}

public class GameplayState : StateBase<string>
{
    public GameplayState() : base(false)
    {
         
    }
    
    public override void OnEnter()
    {
        Debug.Log("GameplayState OnEnter");
    }
    
    public override void OnExit()
    {
        Debug.Log("GameplayState OnExit");
    }
}