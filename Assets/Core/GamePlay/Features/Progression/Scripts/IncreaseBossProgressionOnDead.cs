using UnityEngine;

public class IncreaseBossProgressionOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public void OnDead()
    {
        userData.BossProgressionLevel += 2;
    }
}