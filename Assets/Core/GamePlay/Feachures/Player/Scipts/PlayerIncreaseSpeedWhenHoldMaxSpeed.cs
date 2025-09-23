using UnityEngine;
using UnityEngine.Serialization;

public class PlayerIncreaseSpeedWhenHoldMaxSpeed : MonoBehaviour
{
    public float holdToSpeadUpTime = 1f;
    public float increaseSpeed = 0.1f;

    private float holdMaxSpeedTime = 0f;

    private void Update()
    {
        if (Linker.joystick == null || Linker.player == null)
        {
            return;
        }

        Vector3 direction = Linker.joystick.Input;

        float magnitude = direction.magnitude; //normalize magnitude

        if (magnitude > 0.99f)
        {
            holdMaxSpeedTime += Time.deltaTime;
        }
        else
        {
            holdMaxSpeedTime = 0f;
        }

        float speedFactor = Mathf.Clamp01(holdMaxSpeedTime / holdToSpeadUpTime);
        speedFactor *= increaseSpeed;
        Linker.playerMovement.AdditionalHoldSpeed = speedFactor;
    }
}