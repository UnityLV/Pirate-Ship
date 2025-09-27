using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    private bool faceRight = true;
    private void Update()
    {
        if (input == null || player == null || input.GetDirection().x == 0)
        {
            return;
        }

        faceRight = input.GetDirection().x > 0;
        player.transform.localScale = new Vector3(faceRight ? 1 : -1, 1, 1);
    }
}