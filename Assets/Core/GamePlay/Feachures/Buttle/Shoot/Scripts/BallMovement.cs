using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BallMovement : MonoBehaviour
{
    public Vector2 direction;

    private void FixedUpdate()
    {
        transform.Translate(direction * Time.fixedDeltaTime);
    }
}