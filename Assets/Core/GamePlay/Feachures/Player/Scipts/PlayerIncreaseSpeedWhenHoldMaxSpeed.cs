using UnityEngine;
using UnityEngine.Serialization;


public class PlayerIncreaseSpeedWhenHoldMaxSpeed : MonoBehaviour
{
    public float minHoldToSpeadUpTime = 1f;
    public float holdToMaxSpeadUpTime = 1f;
    [Space]
    public float increaseSpeed = 0.1f;
    public float increaseSpeedRate = 0.1f;
    
    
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
            holdMaxSpeedTime += Time.deltaTime * increaseSpeedRate;
        }
        else
        {
            holdMaxSpeedTime = 0f;
        }

        float speedFactor = Mathf.Clamp01(holdMaxSpeedTime - minHoldToSpeadUpTime / holdToMaxSpeadUpTime);
        speedFactor *= increaseSpeed;
        Linker.playerMovement.AdditionalHoldSpeed = speedFactor;
    }
}