using Core.GamePlay.Features.Tools.Scripts;


public static class BossExtensions
{
    public static void LinkBossHealthToBossProgressSlider(this global::Boss boss)
    {
        if (boss.TryGetComponent(out Health health) && bossHelathSlider != null)
        {
            health.healthSlider = bossHelathSlider;

            bossHelathSlider.maxValue = health.maxHealth;
            bossHelathSlider.value = health.CurrentHealth;
            bossHelathSlider.Enable();

            bossStatesSlider.TryEnableMarks(boss);
        }
    }
}