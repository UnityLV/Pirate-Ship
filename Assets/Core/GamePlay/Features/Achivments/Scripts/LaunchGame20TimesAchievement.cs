using UnityEngine;



// Запусти игру 20 раз
[CreateAssetMenu(menuName = "Achievements/Launch Game 20x")]
public class LaunchGame20TimesAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        Target = 20;
        GameEventBus.OnEnterGameplay += OnLaunch;
    }

    protected override void Unsubscribe()
    {
        GameEventBus.OnEnterGameplay -= OnLaunch;
    }

    private void OnLaunch() => AddProgress(1);
}