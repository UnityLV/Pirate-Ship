using System;
using UnityEngine;
using static Linker;
public class PirateCamera : MonoBehaviour
{
    public float deadZone = 0.1f;
    public Vector2 Offset;
    public float LerpSpeed = 5f;
    private void LateUpdate()
    {
        if (player == null || Linker.camera == null)
        {
            return;
        }

        Transform cameraTransform = Linker.camera.transform;

        //lerp camera to player position
        cameraTransform.position = new Vector3(
            Mathf.Lerp(cameraTransform.position.x, player.transform.position.x + Offset.x, Time.deltaTime * LerpSpeed * 1.4f),
            Mathf.Lerp(cameraTransform.position.y, player.transform.position.y + Offset.y, Time.deltaTime * LerpSpeed),
            cameraTransform.position.z
        );
    }
}