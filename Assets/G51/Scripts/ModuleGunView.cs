using UnityEngine;

public class ModuleGunView : MonoBehaviour
{
    public Transform rotatableTransform;
    public Vector3 lastPos;
    public void LookAt(Vector3 direction)
    {
        lastPos = direction;
        // гарантируем что направление — это вектор, а не цель
        rotatableTransform.up = direction.normalized;
    }

}
