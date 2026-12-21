using UnityEngine;

/// <summary>
/// registers a gun barrel and launches arced shots based on horizontal aim ratio
/// </summary>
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

    public float PreviewArcHeightFactor(Vector2 targetPos)
    {
        Vector2 start = transform.position;
        Vector2 dir = (targetPos - start).normalized;
        return Mathf.Lerp(minArcFactor, maxArcFactor, Mathf.Abs(dir.x));
    }

    public void Spawn(Vector2 targetPos, float toTargetDistance)
    {
        Vector2 start = transform.position;
        arcHeightFactor = PreviewArcHeightFactor(targetPos);
        float arcHeight = Mathf.Max(toTargetDistance, 1f) * arcHeightFactor;

        // Берём Y как смещение по "ширине дуги"
        float offsetY = transform.localPosition.y;

        var bullet = prefab.InstantiateFromPool(start).GetComponentCached<BallMovement>();
        bullet.Launch(start, targetPos, arcHeight, BulletSpeed, offsetY);
    }


}