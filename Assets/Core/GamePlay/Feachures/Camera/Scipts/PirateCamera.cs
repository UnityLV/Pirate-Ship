using System;
using UnityEngine;

public class PirateCamera : MonoBehaviour
{
    public float LerpSpeed = 5f;
    private void LateUpdate()
    {
        if (PiratePlayer.Me == null)
        {
            return;
        }

        //lerp camera to player position
        transform.position = Vector3.Lerp(transform.position,
            new Vector3(PiratePlayer.Me.transform.position.x, PiratePlayer.Me.transform.position.y, transform.position.z),
            Time.deltaTime * LerpSpeed);
    }
}