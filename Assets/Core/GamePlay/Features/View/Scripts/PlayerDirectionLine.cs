using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

public class PlayerDirectionLine : MonoBehaviour
{
    public LineRenderer line;
    public Transform endOfLine;


    private void Update()
    {
        if (player == null)
        {
            return;
        }

        if (moveSystem.enabled == false || moveSystem.Input == Vector2.zero)
        {
            endOfLine.Disable();
        }
        else
        {
            endOfLine.Enable();
        }


        Vector2 from = player.transform.position;

        Vector2 to = moveSystem.DestanationPosition;

        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.widthMultiplier = Mathf.Min((to - from).magnitude, 10) / 4;
        endOfLine.position = to;
    }
}