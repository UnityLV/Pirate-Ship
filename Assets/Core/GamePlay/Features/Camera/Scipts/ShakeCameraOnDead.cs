using UnityEngine;

public class ShakeCameraOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        cameraShake.Shake();
    }
}