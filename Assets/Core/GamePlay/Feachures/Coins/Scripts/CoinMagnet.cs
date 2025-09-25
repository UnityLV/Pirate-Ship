using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

[RequireComponent(typeof(CircleCollider2D))]
public class CoinMagnet : MonoBehaviour
{
    public float force = 5f;

    public AnimationCurve forceCurve;

    //все объекты что в он колладер триггер входят мы притягиваем к себе
    private List<Coin> attractedCoins = new List<Coin>();

    public int Radius
    {
        get => (int)collider.radius;
        set => collider.radius = value;
    }

    private CircleCollider2D collider;

    private void Awake()
    {
        collider = GetComponent<CircleCollider2D>();
    }

    private void FixedUpdate()
    {
        for (int i = attractedCoins.Count - 1; i >= 0; i--)
        {
            Coin coin = attractedCoins[i];
            if (coin == null)
            {
                attractedCoins.RemoveAt(i);
                continue;
            }

            Vector3 pos = coin.transform.position;
            pos -= transform.position;


            //есть направление stickAngle моента когда движеться к нам дожна притягиваться и к этому направления чтобы если монет много они бы выстроились в полоску
            //Debug.unityLogger.Log(angle);
            // // считаем движение
            Vector3 direction = (transform.position - coin.transform.position);
            float magnitude = direction.magnitude;
            float power = forceCurve.Evaluate((1f - Mathf.Clamp01(magnitude / collider.radius)));

            float stickPoser = 0.01f;
            float step = force * stickPoser * (1 - Mathf.Clamp01(magnitude / collider.radius)); // сила сдвига для одного шага

            float angle = ((Mathf.Atan2(pos.y, pos.x) * Mathf.Rad2Deg) + 360) - 22.5f % 360;
            float stickAngle = ClosestAngle(angle);
        
            Vector2 stickForce = Vector3.zero;

            // float noizeSize = magnitude / 100;
            // float noizeScale = 0.3f;
            // Vector3 stickForce = new Vector3(Mathf.PerlinNoise1D(noizeSize)- 0.5f, Mathf.PerlinNoise1D(noizeSize + 1000) - 0.5f,0);
            // stickForce *= noizeScale;

            switch (stickAngle)
            {
                case 0: stickForce.y -= step; break;
                case 45: stickForce.x -= step; break;

                case 90: stickForce.x += step; break;
                case 135: stickForce.y -= step; break;

                case 180: stickForce.y += step; break;
                case 225: stickForce.x += step; break;

                case 270: stickForce.x -= step; break;
                case 315: stickForce.y += step; break;
            }
            
            //Debug.DrawRay(coin.transform.position, stickForce * 10, Color.red);

            float value = (Mathf.Abs(Mathf.DeltaAngle(stickAngle, angle)));
            if (value is > 19 and < 23)
            {
                stickForce = Vector2.zero;
            }

            coin.transform.position += (direction.normalized * force * Time.fixedDeltaTime * power) + (Vector3)stickForce;
            //Debug.Log(Mathf.DeltaAngle(stickAngle,angle));
        }
    }

    private float ClosestAngle(float angle)
    {
        // нормализуем угол (0–360)
        angle = (angle % 360 + 360) % 360;

        // каждое направление через 45°
        float step = 45f;

        // округляем к ближайшему кратному 45
        float closest = Mathf.Round(angle / step) * step;

        // чтобы не получить 360 вместо 0
        if (closest >= 360f)
            closest = 0f;

        return closest;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Coin coin = collision.GetComponent<Coin>();
        if (coin != null)
        {
            attractedCoins.Add(coin);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Coin coin = collision.GetComponent<Coin>();
        if (coin != null)
        {
            attractedCoins.Remove(coin);
        }
    }
}