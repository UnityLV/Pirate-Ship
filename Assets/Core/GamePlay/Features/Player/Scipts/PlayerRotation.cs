using System;
using TMPro;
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
        if (input == null || player == null || input.Direction.x == 0)
        {
            return;
        }

        faceRight = input.Direction.x > 0;
        player.transform.localScale = new Vector3(faceRight ? 1 : -1, 1, 1);
        if (prevDir != faceRight)
        {
            GameEventBus.PlayerChangeDirection?.Invoke();
            prevDir = faceRight;
        }
    }
}