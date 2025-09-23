using System;
using UnityEngine;
using static Linker;
public class PirateCamera : MonoBehaviour
{
    public float LerpSpeed = 5f;
    private void LateUpdate()
    {
        if (player == null || Linker.camera == null)
        {
            return;
        }

        //lerp camera to player position
        Linker.camera.transform.position = 
            Vector3.Lerp(transform.position, new Vector3(player.transform.position.x, player.transform.position.y, transform.position.z),
            Time.deltaTime * LerpSpeed);
    }
}