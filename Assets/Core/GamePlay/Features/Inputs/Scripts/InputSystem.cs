using UnityEngine;

public class InputSystem : MonoBehaviour
{
    public Joystick Joystick;
    public DirectMovement DirectMovement;
    public bool useJoystick;

    public Vector2 Direction
    {
        get
        {
            if (useJoystick)
            {
                return Joystick.Input;
            }

            return DirectMovement.Input;
        }
    }
}