using System;
using UnityEngine;

/// <summary>
/// mirrors playerShootingSystem aim rotation onto the gun sprite (-90 deg for up-facing art)
/// </summary>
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
