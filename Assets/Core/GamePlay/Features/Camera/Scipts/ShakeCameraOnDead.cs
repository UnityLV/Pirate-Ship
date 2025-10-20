using UnityEngine;

public class ShakeCameraOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public void OnDead()
    {
        cameraShake.Shake();
    }
}