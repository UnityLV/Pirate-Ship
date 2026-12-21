using System;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

/// <summary>
/// disables enemy projectile when it leaves camera view
/// </summary>
public class EnemyBall : MonoBehaviour
{
    public Rigidbody2D rb;


    private void OnBecameInvisible()
    {
        this.Disable();
    }

}



// private float rotationSpeed; // Скорость вращения (градусы в секунду)
// private Vector2 currentCenter; // Текущий центр вращения
//
// private float r;
// private float radius;
//
// private void OnDisable()
// {
//     radius = 0;
// }
//
// // Метод для запуска вращения
// public void StartRotation(Vector2 centerOffcet, float speed, float curentAngle,float radius)
// {
//     rotationSpeed = speed;
//     currentCenter = centerOffcet;
//     r = curentAngle;
//     this.radius = radius;
// }
//
//
// private void FixedUpdate()
// {
//     if (radius == 0) return;
//     RotateAroundPivot();
// }
//
//
// public void RotateAroundPivot()
// {
//     radius -= Time.fixedDeltaTime * Shooting.Value;
//     Vector2 position = rb.position;
//     float x = currentCenter.x + Mathf.Cos(r) * radius;
//     float y = currentCenter.y + Mathf.Sin(r) * radius;
//
//     Vector2 previousAngleOffcet = new Vector2(x, y);
//     position -= previousAngleOffcet;
//     // // Поворачиваем оффсет на заданный угол
//     r += Time.fixedDeltaTime * rotationSpeed;
//     x = currentCenter.x + Mathf.Cos(r) * radius;
//     y = currentCenter.y + Mathf.Sin(r) * radius;
//     previousAngleOffcet = new Vector2(x, y);
//
//     position += previousAngleOffcet;
//
//     rb.MovePosition(position + rb.linearVelocity * Time.fixedDeltaTime);
// }