using UnityEngine;
using UnityHFSM;

public class InitState : StateBase<string>
{

    public InitState() : base(false)
    {
        
    }

    public override void OnEnter()
    {
        Debug.Log("InitState OnEnter");

        userData.coins = UserData.startingGold;
    }


    public override void OnExit()
    {
        Debug.Log("InitState OnExit");
        GameEventBus.OnEnterGameplay?.Invoke();
    }
}