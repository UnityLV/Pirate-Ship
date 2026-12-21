using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

/// <summary>
/// pulls coins inside the trigger toward this object until picked up or disabled
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class CoinMagnet : MonoBehaviour
{
    public float force = 5f;
    // nudges coins into 8 radial lanes (45 deg steps) instead of straight lines
    public bool edgeStick = false;
    public AnimationCurve forceCurve;

    //все объекты что в он колладер триггер входят мы притягиваем к себе и не отпускаем до подбора/выключения
    private readonly List<TrackedCoin> attractedCoins = new();

    // pairs coin with spawnVersion so a pooled respawn isn't dragged by a stale entry
    private struct TrackedCoin
    {
        public Coin coin;
        public int spawnVersion;
    }

    public int Radius //from upgrades
    {
        get => (int)collider.radius;
        set => collider.radius = value;
    }

    public CircleCollider2D collider;


    private void FixedUpdate()
    {
        if (collider == null || collider.radius <= 0f) return;

        for (int i = attractedCoins.Count - 1; i >= 0; i--)
        {
            TrackedCoin tracked = attractedCoins[i];
            Coin coin = tracked.coin;
            if (coin == null || coin.gameObject.activeInHierarchy == false || coin.SpawnVersion != tracked.spawnVersion)
            {
                int last = attractedCoins.Count - 1;
                attractedCoins[i] = attractedCoins[last];
                attractedCoins.RemoveAt(last);
                continue;
            }

            Vector3 pos = coin.transform.position - transform.position;
            Vector2 direction = transform.position - coin.transform.position;
            float magnitude = direction.magnitude;
            float distanceScale = forceCurve.Evaluate(1f - Mathf.Clamp01(magnitude / collider.radius));
            Vector2 stickForce = Vector3.zero;
            if (edgeStick)
            {
                float stickPoser = 0.05f;
                float step = force * stickPoser *
                             (1 - Mathf.Clamp01(magnitude / collider.radius)); // сила сдвига для одного шага
                //Debug.DrawRay(coin.transform.position, Vector3.one * (1 - Mathf.Clamp01(magnitude / collider.radius)) , Color.red);

                float angleOffcet = -22.5f;
                float angle = (((Mathf.Atan2(pos.y, pos.x) * Mathf.Rad2Deg) + 360) + angleOffcet) % 360;
                float stickAngle = ClosestAngle(angle);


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

                stickForce = AntiJittering(stickAngle, angle, stickForce);
            }

            //Debug.DrawRay(coin.transform.position, stickForce * 10, Color.red);
            Vector2 newMagnetData = Vector3.Lerp(coin.magnetLinesStickForce, (Vector3)stickForce, 0.05f);
            coin.magnetLinesStickForce = newMagnetData;
            if (coin.rb.bodyType == RigidbodyType2D.Kinematic)
            {
                coin.rb.MovePosition(coin.rb.position +
                                     (direction.normalized * force * Time.fixedDeltaTime * distanceScale) +
                                     newMagnetData);
            }
            else
            {
                coin.rb.AddForce(
                    ((direction.normalized * force * Time.fixedDeltaTime * (distanceScale * 2f)) + newMagnetData) * 10f,
                    ForceMode2D.Force);
            }
            //Debug.Log(Mathf.DeltaAngle(stickAngle, angle) + $"Angle {angle} StickAngle {stickAngle}");
        }
    }

    /// <summary>
    /// remove jittering when angle is close to stick angle
    /// </summary>
    /// <param name="stickAngle"></param>
    /// <param name="angle"></param>
    /// <param name="stickForce"></param>
    /// <returns></returns>
    private static Vector2 AntiJittering(float stickAngle, float angle, Vector2 stickForce)
    {
        float delta = Mathf.Abs((Mathf.DeltaAngle(stickAngle, angle)));

        if (delta is > 19 and < 22)
        {
            if (angle is > 65 and < 70)
            {
                stickForce = Vector2.zero;
            }

            if (angle is > 155 and < 160)
            {
                stickForce = Vector2.zero;
            }

            if (angle is > 245 and < 250)
            {
                stickForce = Vector2.zero;
            }

            if (angle is > 335 and < 340)
            {
                stickForce = Vector2.zero;
            }
        }

        return stickForce;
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
        if (!collision.TryGetComponent(out Coin coin)) return;

        int version = coin.SpawnVersion;
        for (int i = 0; i < attractedCoins.Count; i++)
        {
            if (attractedCoins[i].coin == coin)
            {
                var updated = attractedCoins[i];
                updated.spawnVersion = version;
                attractedCoins[i] = updated;
                return;
            }
        }

        attractedCoins.Add(new TrackedCoin { coin = coin, spawnVersion = version });
    }
}