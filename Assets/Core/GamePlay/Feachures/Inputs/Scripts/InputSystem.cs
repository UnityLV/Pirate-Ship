using UnityEngine;

public class InputSystem : MonoBehaviour
{
    public bool useJoystick;

    public Vector2 Direction
    {
        get
        {
            if (useJoystick)
            {
                return joystick.Input;
            }
            return Vector2.zero;
        }
    }
}
