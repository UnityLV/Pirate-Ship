using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    Vector2 startPos, endPos, controlPoint;
    float totalLength = 1f;
    float travelled = 0f;
    public float moveSpeed = 25f; // желаемая постоянная скорость

    public void Launch(Vector2 from, Vector2 to, float height, float speed)
    {
        startPos = from;
        endPos = to;
        controlPoint = (from + to) * 0.5f + Vector2.up * height;
        moveSpeed = speed;
        travelled = 0;
        totalLength = GetArcLength(30); // сэмплов обычно 20-40 достаточно
        transform.position = from;
    }

    void Update()
    {
    

        travelled += moveSpeed * Time.deltaTime;
        float t = Mathf.Clamp01(travelled / totalLength);

        transform.position = GetBezier(t);

        // Поворот по траектории
        if (t < 1f)
        {
            Vector2 dir = GetBezierTangent(t);
            if (dir != Vector2.zero)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
        else
        {
            this.Disable();
        }
    }

    Vector2 GetBezier(float t)
    {
        return Mathf.Pow(1 - t, 2) * startPos
               + 2 * (1 - t) * t * controlPoint
               + Mathf.Pow(t, 2) * endPos;
    }
    Vector2 GetBezierTangent(float t)
    {
        return 2 * (1 - t) * (controlPoint - startPos) + 2 * t * (endPos - controlPoint);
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