//stage 0 - rotate rings, shoot when 
//stage 1 - shoot move bullets, faster
//stage 2 - rotate faster, shoot event more bullets


using Sirenix.OdinInspector;

public class Boss2Stages : BossStages
{
    public Shooting shooting;
    public Shooting shootingRing;

    public override float[] healthLeftPercentStages { get; } = new[] { 0.66f, 0.33f };

    protected override void OnValidate()
    {
        base.OnValidate();
        shooting = GetComponent<Shooting>();
    }

    [Button]
    protected override void EnterStage(int index)
    {
        if (index == 0)
        {
            shooting.extraBulletsCount = 4;
            shootingRing.FireRate *= 1.2f;
            shootingRing.rotationSpeed *=  1.2f;
        }

        if (index == 1)
        {
            shooting.FireRate = 1.5f;
            shooting.extraBulletsCount = 6;
            
            shootingRing.FireRate *=  1.2f;
            shootingRing.rotationSpeed *=  1.2f;
        }
    }
}