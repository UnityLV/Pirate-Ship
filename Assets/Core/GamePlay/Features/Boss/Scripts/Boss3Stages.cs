using System;

/// <summary>
/// first stage shoot rings of projectile, shoot umbrella lines - create ring projectile shooting
/// second rings bigger, shoot lines, shoot umbrella faster
/// third stage start moving to player
/// after dead, rise from dead and new secret stage with very hight speed, shoot rings by spread
/// </summary>
public class Boss3Stages : BossStages
{
    public Shooting umbrella;
    public Shooting ring;
    public Shooting ringOfFire;
    public override float[] healthLeftPercentStages { get; } = new[] { 0.66f, 0.33f };

    private void OnDestroy()
    {
        if (CanFireDeathBurst(ringOfFire))
        {
            ringOfFire.Shoot();
        }
    }


    protected override void EnterStage(int index)
    {
        ringOfFire.BulletSpeed *= 1.2f;
        umbrella.BulletSpeed *= 1.2f;
        ring.BulletSpeed *= 1.2f;

        ringOfFire.Shoot();
        switch (index)
        {
            case 0:
                umbrella.FireRate *= 1.3f;
                ring.ringRadius *= 1.2f;
                ring.ballsInOneShoot += 4;
                var move0 = GetComponent<EnemyMovement>() ?? gameObject.AddComponent<EnemyMovement>();
                move0.speed = 1;
                break;

            case 1:
                umbrella.FireRate *= 1.3f;
                ring.ringRadius *= 1.2f;
                ring.ballsInOneShoot += 4;
                var move1 = GetComponent<EnemyMovement>() ?? gameObject.AddComponent<EnemyMovement>();
                move1.speed = 3;
                break;
        }
    }
}