using Ami.BroAudio.Runtime;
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
        SoundManager.Init();
        Application.targetFrameRate = 60;
        userData.coins = UserData.startingGold;

#if UNITY_EDITOR
        userData.coins += 1000;
#endif
        shipViewSpawner.CreateShipWithLevel(1);
    }


    public override void OnExit()
    {
        Debug.Log("InitState OnExit");
        Event.EnterGame?.Invoke();
    }
}