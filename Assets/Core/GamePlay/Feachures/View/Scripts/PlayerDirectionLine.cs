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
        
        Vector2 from = player.transform.position;
        Vector2 to = input.Direction * playerRB.linearVelocity.magnitude / 2;

        line.SetPosition(1, to);
        line.widthMultiplier = to.magnitude /4;
        endOfLine.localPosition = to;

    }
}