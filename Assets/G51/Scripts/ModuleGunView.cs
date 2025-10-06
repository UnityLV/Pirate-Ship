using UnityEngine;

public class ModuleGunView : MonoBehaviour
{
    public Transform rotatableTransform;

    public void LookAt(Vector3 pos)
    {
        rotatableTransform.up = pos - rotatableTransform.position;
    }
}
