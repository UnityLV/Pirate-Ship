using System;
using UnityEngine;
using UnityEngine.Animations;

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

        if (input.Direction == Vector2.zero)
        {
            endOfLine.gameObject.SetActive(false);
        }
        else
        {
            endOfLine.gameObject.SetActive(true);
        }

        Vector2 from = player.transform.position;
        Vector2 to = input.Direction * playerRB.linearVelocity.magnitude / 2;

        line.SetPosition(1, to);
        line.widthMultiplier = to.magnitude / 4;
        endOfLine.localPosition = to;
    }
}