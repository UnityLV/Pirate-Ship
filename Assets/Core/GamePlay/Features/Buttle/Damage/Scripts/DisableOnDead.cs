using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

public class DisableOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public void OnDead()
    {
        this.Disable();
    }
}