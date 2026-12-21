using Ami.BroAudio.Runtime;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// gives starting gold, spawns level 1 ship and fires EnterGame on exit
/// </summary>
public class InitState : StateBase<string>
{
    private const bool GrantEditorBonusCoins = false;

    public InitState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("InitState OnEnter");

        userData.coins = UserData.startingGold;
        userData.runCoinsEarned = 0;
        userData.BossProgressionLevel = 0;
        userData.ShipLevel = 1;

#if UNITY_EDITOR
        if (GrantEditorBonusCoins)
        {
            userData.coins += 1000;
        }
#endif
        shipViewSpawner.CreateShipWithLevel(1);
    }


    public override void OnExit()
    {
        Debug.Log("InitState OnExit");
        Event.EnterGame?.Invoke();
    }
}