using UnityEngine;

public class IncreaseProgressionOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        userData.ProgressionLevel += 1;
    }
}