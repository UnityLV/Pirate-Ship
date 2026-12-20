//stage 0 - rotate rings, shoot when 
//stage 1 - shoot move bullets, faster
//stage 2 - rotate faster, shoot event more bullets


using NaughtyAttributes;

public class Boss2Stages : BossStages
{
    public Shooting shooting;
    public Shooting shootingRing;
    public Shooting ringOfFire;
    public Boss2RingSates ringSates;
    public override float[] healthLeftPercentStages { get; } = new[] { 0.66f, 0.33f };
    private void OnDestroy()
    {
        if (CanFireDeathBurst(ringOfFire))
        {
            ringOfFire.Shoot();
        }
    }


    [Button]
    protected override void EnterStage(int index)
    {
        ringOfFire.Shoot();
        ringSates.needToCloseRing = true;
        
        if (index == 0)
        {
            shooting.bulletsSeparate *= 1.1f;
            shooting.ballsInOneShoot = 4;
            shooting.shoots = 8;
            
            shootingRing.FireRate *= 1.4f;
            shootingRing.rotationSpeed *=  2f;
            shootingRing.BulletSpeed *= 1.1f;

        }

        if (index == 1)
        {
            shooting.bulletsSeparate *= 1.1f;
            shooting.ballsInOneShoot = 6;
            
            shootingRing.FireRate *=  1.5f;
            shootingRing.rotationSpeed *=  2f;
            shootingRing.BulletSpeed *= 1.2f;
        }
    }
}