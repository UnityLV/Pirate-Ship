public class Boss3_1Stages : BossStages
{
    public Shooting umbrella;
    public Shooting ring;
    public Shooting wave;
    public override float[] healthLeftPercentStages { get; } = new[] { 0.1f };

    protected override void OnDisable()
    {
        if (CanFireDeathBurst(wave))
        {
            wave.Shoot();
        }
        base.OnDisable();
    }
    
    private void Awake()
    {
        wave.BulletSpeed *= 1.2f;
        umbrella.BulletSpeed *= 1.2f;
        ring.BulletSpeed *= 1.5f;

        wave.BulletSpeed *= 1.2f;
        umbrella.BulletSpeed *= 1.2f;
        ring.BulletSpeed *= 1.5f;


        umbrella.FireRate *= 1.3f;
        ring.ringRadius *= 1.2f;
        ring.ballsInOneShoot += 4;
        gameObject.AddComponent<EnemyMovement>().speed = 1;

        umbrella.FireRate *= 1.3f;
        ring.ringRadius *= 1.2f;
        ring.ballsInOneShoot += 4;
        gameObject.GetComponent<EnemyMovement>().speed = 8;
    }

    protected override void EnterStage(int index)
    {
        wave.Shoot();
    }
}