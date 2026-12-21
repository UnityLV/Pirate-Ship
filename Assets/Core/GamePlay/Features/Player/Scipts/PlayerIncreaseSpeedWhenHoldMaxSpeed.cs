using UnityEngine;

/// <summary>
/// builds up AdditionalHoldSpeed while holding near full input (> 0.9) past minHoldToSpeadUpTime
/// </summary>
public class PlayerIncreaseSpeedWhenHoldMaxSpeed : MonoBehaviour
{
    public float minHoldToSpeadUpTime = 1f;
    public float holdToMaxSpeadUpTime = 1f;
    [Space]
    public float increaseSpeed = 0.1f;
    public float increaseSpeedRate = 0.1f;
    public float decreaseSpeedRate = 1.5f;
    
    
    private float holdMaxSpeedTime = 0f;

    private void Update()
    {
        if (moveSystem == null || Linker.player == null )
        {
            return;
        }

        Vector2 direction = moveSystem;

        float magnitude = direction.magnitude; //normalize magnitude
        float maxHoldTime = minHoldToSpeadUpTime + Mathf.Max(0f, holdToMaxSpeadUpTime);

        if (magnitude > 0.9f)
        {
            holdMaxSpeedTime = Mathf.Min(holdMaxSpeedTime + Time.deltaTime * increaseSpeedRate, maxHoldTime);
        }
        else
        {
            holdMaxSpeedTime = Mathf.Max(0f, holdMaxSpeedTime - Time.deltaTime * decreaseSpeedRate);
        }

        float speedFactor = holdToMaxSpeadUpTime > 0f
            ? Mathf.Clamp01((holdMaxSpeedTime - minHoldToSpeadUpTime) / holdToMaxSpeadUpTime)
            : (holdMaxSpeedTime >= minHoldToSpeadUpTime ? 1f : 0f);
        speedFactor *= increaseSpeed;
        Linker.playerMovement.AdditionalHoldSpeed = speedFactor;
    }
}