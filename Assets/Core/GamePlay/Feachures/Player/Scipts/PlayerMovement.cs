using System;
using System.Data.Common;
using UnityEngine;
using static Linker;

public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;

    private void Update()
    {
        if (joystick == null || player == null)
        {
            return;
        }

        Vector3 direction = Vector3.zero + (Vector3)joystick.input;
        
        float magnitude = direction.magnitude;//normalize magnitude
        magnitude = speedCurve.Evaluate(magnitude);
        player.transform.Translate(direction.normalized * Time.deltaTime * Speed * magnitude);
    }
}