using System;
using System.Data.Common;
using UnityEngine;
using UnityEngine.Serialization;
using static Linker;

public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;
    [HideInInspector] public float AdditionalHoldSpeed;

    private void Awake()
    {
        playerMovement = this;
    }

    private void Update()
    {
        if (joystick == null || player == null)
        {
            return;
        }

        Vector3 direction = joystick.Input;

        float magnitude = direction.magnitude; 
        Debug.Log(magnitude);
        magnitude = speedCurve.Evaluate(magnitude);
        player.transform.Translate(direction.normalized * Time.deltaTime * (Speed + AdditionalHoldSpeed) * magnitude);
    }
}