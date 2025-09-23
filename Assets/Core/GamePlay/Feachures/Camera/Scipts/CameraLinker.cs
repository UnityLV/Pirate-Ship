using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraLinker : MonoBehaviour
{
    private void Awake()
    {
        Linker.camera = GetComponent<Camera>();
    }
}