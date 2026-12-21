public class Boss3_1Stages : BossStages
{
    public Shooting umbrella;
    public Shooting ring;
    public Shooting wave;
    public override float[] healthLeftPercentStages { get; } = new[] { 0.1f };

    protected override void OnBossDead()
    {
        FireDeathBurst(wave);
    }
    
    private void Awake()
    {
        // Preserves Boss 3's two prior phase escalations stacked on Boss 3.1's base prefab values:
        // bullet speed 1.2^2 (wave/umbrella), 1.5^2 (ring), fire rate 1.3^2, ring radius 1.2^2, +8 balls.
        if (wave != null) wave.BulletSpeed *= 1.44f;
        if (umbrella != null)
        {
            umbrella.BulletSpeed *= 1.44f;
            umbrella.FireRate *= 1.69f;
        }
        if (ring != null)
        {
            ring.BulletSpeed *= 2.25f;
            ring.ringRadius *= 1.44f;
            ring.ballsInOneShoot += 8;
        }

        var move = GetComponent<EnemyMovement>() ?? gameObject.AddComponent<EnemyMovement>();
        move.speed = 8;
    }

    protected override void EnterStage(int index)
    {
        wave.Shoot();
    }
}