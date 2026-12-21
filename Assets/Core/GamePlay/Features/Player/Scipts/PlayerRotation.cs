using UnityEngine;


/// <summary>
/// flips player horizontally with input direction and fires PlayerChangeDirection on turn
/// </summary>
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
        Vector3 scale = player.transform.localScale;
        player.transform.localScale = new Vector3(Mathf.Abs(scale.x) * (faceRight ? 1 : -1), scale.y, scale.z);
        if (prevDir != faceRight)
        {
            Event.PlayerChangeDirection?.Invoke();
            prevDir = faceRight;
        }
    }
}