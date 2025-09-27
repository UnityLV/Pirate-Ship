using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BallMovement : MonoBehaviour
{
    public Vector2 direction;

    private void Update()
    {
        transform.Translate(direction * Time.deltaTime);
    }
}