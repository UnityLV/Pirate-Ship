using UnityEngine;

public class InputSystem : MonoBehaviour
{
    public bool useJoystick;

    public Vector2 GetDirection()
    {
        if (useJoystick)
        {
            return joystick.Input;
        }
        return Vector2.zero;
        

    }
}
