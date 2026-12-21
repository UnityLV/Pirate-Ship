using System;

/// <summary>
/// boss 1 phases: faster spread shot, then rotating stream
/// </summary>
public class Boss1Stages : BossStages
{
    public Shooting shooting;
    public Shooting ringOfFire;
    public override float[] healthLeftPercentStages { get; } = new[] { 0.66f, 0.33f };

    protected override void OnValidate()
    {
        base.OnValidate();
        shooting = GetComponent<Shooting>();
    }

    protected override void OnBossDead()
    {
        FireDeathBurst(ringOfFire);
    }

    protected override void EnterStage(int index)
    {
        ringOfFire.Shoot();
        if (index == 0)
        {
            shooting.FireRate = 2;
            shooting.shoots = 7;
            shooting.shootsSeparateAngle = 45;
        }

        if (index == 1)
        {
            shooting.FireRate = 3;
            shooting.shoots = 7;
            shooting.shootsSeparateAngle = 45;
            shooting.rotationSpeed = 45;
        }
       
    }
    
    
}