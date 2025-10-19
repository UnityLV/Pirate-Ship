

/// <summary>
/// first stage shoot rings of projectile, shoot umbrella lines
/// second rings bigger, shoot lines, shoot umbrella faster
/// third stage start moving to player
/// after dead, rise from dead and new secret stage with very hight speed, shoot rings by spread
/// </summary>



public class Boss3Stages : BossStages
{
    public override float[] healthLeftPercentStages { get; }
    protected override void EnterStage(int index)
    {
        
    }
}