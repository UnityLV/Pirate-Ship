using UnityEngine;

public class IncreaseProgressionOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        UserData.BossProgressionLevel += 2;
    }
}