using UnityEngine;
using UnityHFSM;

public class DeadState : StateBase<string>
{
    public DeadState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("DeadState OnEnter");
        playerHelath.gameObject.SetActive(false);
        menuButton.gameObject.SetActive(false);
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("DeadState OnExit");
    }
}