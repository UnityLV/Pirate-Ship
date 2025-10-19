using UnityEngine;

public class IncreaseBossProgressionOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        userData.BossProgressionLevel += 2;
    }
}