using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;
    public float ExtraSpeed = 0;//from upgrade
    [HideInInspector] public float AdditionalHoldSpeed;

    private float FinalSpeed => Speed + AdditionalHoldSpeed + ExtraSpeed;
    
    Vector3 direction = Vector3.zero;
    private void FixedUpdate()
    {
        //return;
        if (input == null || player == null)
        {
            //return;
        }

        if (input.Direction == Vector2.zero && input.useJoystick)
        {
            direction = Vector3.Lerp(direction, input.Direction, Time.fixedDeltaTime * 5);
        }
        else
        {
            direction = input.Direction;
        }

        float magnitude = speedCurve.Evaluate(direction.magnitude);

        if (FinalSpeed > 30 && input.useJoystick == false)
        {
            playerRB.MovePosition(input.DirectMovement.targetPos);
        }
        else
        {
            playerRB.linearVelocity = direction.normalized * (FinalSpeed * magnitude);

        }
    
    }
    
}