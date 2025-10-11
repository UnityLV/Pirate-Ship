using UnityEngine;

public class PlayerBallsSpawner : MonoBehaviour
{
    public Poolable prefab;
    public static float BulletSpeed = 25;

    [Header("Duga values")] public float minArcFactor = 0.1f; // плоская дуга (вверх/вниз)
    public float maxArcFactor = 0.7f; // высокая дуга (сбоку)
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
        targetPos += (Vector2)transform.TransformVector(transform.localPosition);

        Vector2 start = transform.position;
        Vector2 dir = (targetPos - start).normalized;

        // SIDE Factor — чем ближе к горизонтали, тем выше дуга
        float sideFactor = Mathf.Abs(dir.x);

        // Итоговая высота дуги для этого выстрела
        arcHeightFactor = Mathf.Lerp(minArcFactor, maxArcFactor, sideFactor);

        float arcHeight = Mathf.Max(toTargetDistance, 1f) * arcHeightFactor;

        var bullet = prefab.GetFromPool(start).GetComponent<BallMovement>();
        bullet.Launch(start, targetPos, arcHeight, BulletSpeed);
    }
}