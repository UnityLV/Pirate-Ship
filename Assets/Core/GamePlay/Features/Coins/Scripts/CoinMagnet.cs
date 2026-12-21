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
        if (collider == null || collider.radius <= 0f || attractedCoins.Count == 0) return;

        Vector2 magnetPos = transform.position;
        float radius = collider.radius;
        float invRadius = 1f / radius;
        float dt = Time.fixedDeltaTime;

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

            Vector2 coinPos = coin.transform.position;
            Vector2 pos = coinPos - magnetPos;
            Vector2 direction = -pos;
            float sqrMag = direction.sqrMagnitude;
            float magnitude = sqrMag > 0.000001f ? Mathf.Sqrt(sqrMag) : 0.001f;
            Vector2 dirNorm = sqrMag > 0.000001f ? direction / magnitude : Vector2.zero;
            float normDist = Mathf.Clamp01(magnitude * invRadius);
            float distanceScale = forceCurve.Evaluate(1f - normDist);
            Vector2 stickForce = Vector2.zero;
            if (edgeStick)
            {
                const float stickPoser = 0.05f;
                float step = force * stickPoser * (1f - normDist);
                const float angleOffcet = -22.5f;
                float angle = (((Mathf.Atan2(pos.y, pos.x) * Mathf.Rad2Deg) + 360f) + angleOffcet) % 360f;
                float stickAngle = ClosestAngle(angle);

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

            Vector2 newMagnetData = Vector2.Lerp(coin.magnetLinesStickForce, stickForce, 0.05f);
            coin.magnetLinesStickForce = newMagnetData;
            if (coin.rb.bodyType == RigidbodyType2D.Kinematic)
            {
                coin.rb.MovePosition(coin.rb.position + (dirNorm * (force * dt * distanceScale)) + newMagnetData);
            }
            else
            {
                coin.rb.AddForce(((dirNorm * (force * dt * (distanceScale * 2f))) + newMagnetData) * 10f, ForceMode2D.Force);
            }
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