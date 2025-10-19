//stage 0 - rotate rings, shoot when 
//stage 1 - shoot move bullets, faster
//stage 2 - rotate faster, shoot event more bullets


using Sirenix.OdinInspector;

public class Boss2Stages : BossStages
{
    public Shooting shooting;
    public Shooting shootingRing;

    public override float[] healthLeftPercentStages { get; } = new[] { 0.66f, 0.33f };
    

    [Button]
    protected override void EnterStage(int index)
    {
        if (index == 0)
        {
            shooting.bulletsSeparateAngle *= 1.1f;
            shooting.extraBulletsCount = 4;
            
            shootingRing.FireRate *= 1.4f;
            shootingRing.rotationSpeed *=  2f;
            shootingRing.BulletSpeed *= 1.1f;

        }

        if (index == 1)
        {
            shooting.bulletsSeparateAngle *= 1.1f;
            shooting.extraBulletsCount = 6;
            
            shootingRing.FireRate *=  1.5f;
            shootingRing.rotationSpeed *=  2f;
            shootingRing.BulletSpeed *= 1.2f;
        }
    }
}