using Core.GamePlay.Features.Tools.Scripts;


public static class BossExtensions
{
    public static void LinkBossHealthToBossProgressSlider(this global::Boss boss)
    {
        if (boss.TryGetComponent(out Health health))
        {
            health.healthSlider = bossHelathSlider;

            bossHelathSlider.value = bossHelathSlider.maxValue;
            bossHelathSlider.Enable();

            bossStatesSlider.TryEnableMarks(boss);
        }
    }
}