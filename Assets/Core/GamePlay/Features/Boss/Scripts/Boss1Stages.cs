using System;
using TMPro;

public class Boss1Stages : Stages
{
    public Shooting shooting;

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
            
        }
       
    }
}