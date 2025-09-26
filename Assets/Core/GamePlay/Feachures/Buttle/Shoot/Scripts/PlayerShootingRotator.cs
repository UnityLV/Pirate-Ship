using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerShootingRotator : MonoBehaviour
{
    private void Awake()
    {
        shootingRotator = this;
    }

    [Button]
    public void SetDirection(Vector2 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));
    }
    
}