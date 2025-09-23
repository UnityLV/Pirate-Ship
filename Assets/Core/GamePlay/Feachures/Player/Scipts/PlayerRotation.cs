using UnityEngine;
using static Linker;
public class PlayerRotation : MonoBehaviour
{
    private bool faceRight = true;
    private void Update()
    {
        if (joystick == null || player == null || joystick.Input.x == 0)
        {
            return;
        }

        faceRight = joystick.Input.x > 0;
        player.transform.localScale = new Vector3(faceRight ? 1 : -1, faceRight ? 1 : -1, 1);
    }
}