using System;
using UnityEngine;

public class ModuleGunView : MonoBehaviour
{
    public Transform rotatableTransform;
    

    private void Update()
    {
        Vector3 eulerAngles = playerShootingSystem.transform.rotation.eulerAngles;
        eulerAngles.z -= 90;
        rotatableTransform.rotation = Quaternion.Euler(eulerAngles);
    }
}
