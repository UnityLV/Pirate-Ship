using UnityEngine;


public class PlayerRotation : MonoBehaviour
{
    private bool faceRight = true;
    private bool prevDir;


    private void Start()
    {
        prevDir = faceRight;
    }

    private void Update()
    {
        if (moveSystem == null || player == null  || moveSystem.Input.x == 0)
        {
            return;
        }

        faceRight = moveSystem.Input.x > 0;
        player.transform.localScale = new Vector3(faceRight ? 1 : -1, 1, 1);
        if (prevDir != faceRight)
        {
            Event.PlayerChangeDirection?.Invoke();
            prevDir = faceRight;
        }
    }
}