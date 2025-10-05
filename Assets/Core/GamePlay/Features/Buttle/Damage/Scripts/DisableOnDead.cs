using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

public class DisableOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        this.Disable();
    }
}