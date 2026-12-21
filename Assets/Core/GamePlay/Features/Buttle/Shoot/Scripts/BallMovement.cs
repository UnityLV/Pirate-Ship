using System;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

/// <summary>
/// moves a projectile along a quadratic bezier arc with a perpendicular lane offset
/// </summary>
public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    Vector2 startPos, endPos, controlPoint;
    float totalLength = 1f;
    float travelled = 0f;
    public float moveSpeed = 25f;

    private float offsetY;

    private void OnValidate()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 from, Vector2 to, float height, float speed, float offsetY)
    {
        startPos = from;
        endPos = to;
        controlPoint = (from + to) * 0.5f + Vector2.up * height;
        moveSpeed = speed;
        travelled = 0;
        totalLength = Mathf.Max(0.001f, GetArcLength(30));

        this.offsetY = offsetY;
        rb.position = from;
        updatesToDisable = 0;
    }

    // waits one extra fixed step after t=1 so trigger hits register before disabling
    private int updatesToDisable = 0;

    void FixedUpdate()
    {
        if (updatesToDisable > 0)
        {
            updatesToDisable--;
            if (updatesToDisable == 0)
            {
                this.Disable();
            }
            return;
        }

        travelled += moveSpeed * Time.fixedDeltaTime;
        float t = Mathf.Clamp01(travelled / totalLength);

        Vector2 bezierPos = GetBezier(t);
        Vector2 tangent = GetBezierTangent(t).normalized;
        Vector2 perp = new Vector2(-tangent.y, tangent.x);

        // ВСЕГДА держим дуги параллельно: каждая дуга на offsetY от центра
        rb.MovePosition(bezierPos + perp * offsetY);
        // Поворот по ходу
        if (t < 1f)
        {
            if (tangent != Vector2.zero)
            {
                float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
                rb.rotation = angle;
            }
        }
        else 
        {
            updatesToDisable = 1;
        }
    }

    Vector2 GetBezier(float t)
    {
        float u = 1f - t;
        return u * u * startPos
               + 2f * u * t * controlPoint
               + t * t * endPos;
    }

    Vector2 GetBezierTangent(float t)
    {
        return 2 * (1 - t) * (controlPoint - startPos)
               + 2 * t * (endPos - controlPoint);
    }

    float GetArcLength(int samples)
    {
        float length = 0;
        Vector2 prev = startPos;
        for (int i = 1; i <= samples; i++)
        {
            float t = (float)i / samples;
            Vector2 p = GetBezier(t);
            length += (p - prev).magnitude;
            prev = p;
        }

        return length;
    }
}