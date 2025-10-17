using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

public class PlayerDirectionLine : MonoBehaviour
{
    public LineRenderer line;
    public Transform endOfLine;
    private float velocity;

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        if (input.Direction == Vector2.zero)
        {
            endOfLine.Disable();
        }
        else
        {
            endOfLine.Enable();
        }

        velocity = Mathf.Lerp(velocity, playerRB.linearVelocity.magnitude, 1f * Time.deltaTime);
        if (playerRB.linearVelocity == Vector2.zero)
        {
            velocity = 0;
        }

        if (playerRB.linearVelocity.magnitude < velocity)
        {
            velocity = playerRB.linearVelocity.magnitude;
        }

        Vector2 from = player.transform.position;

        Vector2 to = default;
        if (input.useJoystick)
        {
            to = input.Direction * (velocity + 1) / 1;
            to += from;
        }
        else
        {
            to = input.DirectMovement.targetPos;
        }

        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.widthMultiplier = Mathf.Min(velocity,10) / 4;
        endOfLine.position = to;
    }
}