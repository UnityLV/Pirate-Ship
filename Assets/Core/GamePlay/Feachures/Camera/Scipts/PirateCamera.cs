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

        Transform cameraTransform = Linker.camera.transform;

        //lerp camera to player position
        cameraTransform.position = 
            Vector3.Lerp(cameraTransform.position, new Vector3(player.transform.position.x, player.transform.position.y, cameraTransform.position.z),
            Time.deltaTime * LerpSpeed);
    }
}