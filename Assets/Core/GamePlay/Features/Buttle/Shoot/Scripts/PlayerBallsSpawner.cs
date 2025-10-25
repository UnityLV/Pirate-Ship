using UnityEngine;

public class PlayerBallsSpawner : MonoBehaviour
{
    public Poolable prefab;
    public static float BulletSpeed = 35;

    private float minArcFactor = 0; // плоская дуга (вверх/вниз)
    private float maxArcFactor = 0.7f; // высокая дуга (сбоку)
    public float arcHeightFactor;

    private void OnEnable()
    {
        playerShootingSystem.StartMe(this);
    }

    private void OnDisable()
    {
        playerShootingSystem.Forget(this);
    }

    public void Spawn(Vector2 targetPos, float toTargetDistance)
    {
        Vector2 start = transform.position;
        Vector2 dir = (targetPos - start).normalized;

        float sideFactor = Mathf.Abs(dir.x);
        arcHeightFactor = Mathf.Lerp(minArcFactor, maxArcFactor, sideFactor);
        float arcHeight = Mathf.Max(toTargetDistance, 1f) * arcHeightFactor;

        // Берём Y как смещение по "ширине дуги"
        float offsetY = transform.localPosition.y;

        var bullet = prefab.InstantiateFromPool(start).GetComponentCached<BallMovement>();
        bullet.Launch(start, targetPos, arcHeight, BulletSpeed, offsetY);
    }


}