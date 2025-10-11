using System;
using DG.Tweening;
using TMPro;

public class Boss1Stages : BossStages
{
    public Shooting shooting;

    public override float[] healthLeftPercentStages { get; } = new[] { 0.66f, 0.33f };

    protected override void OnValidate()
    {
        base.OnValidate();
        shooting = GetComponent<Shooting>();
    }

    protected override void EnterStage(int index)
    {
        if (index == 0)
        {
            shooting.FireRate = 2;
            shooting.extraBulletsCount = 7;
            shooting.bulletsSeparateAngle = 45;
        }

        if (index == 1)
        {
            shooting.FireRate = 3;
            shooting.extraBulletsCount = 7;
            shooting.bulletsSeparateAngle = 45;
            shooting.rotationSpeed = 45;
        }
       
    }
}