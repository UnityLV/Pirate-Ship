using UnityEngine;



// Запусти игру 20 раз
[CreateAssetMenu(menuName = "Achievements/Launch Game 20x")]
public class LaunchGame20TimesAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        Target = 20;
        Event.EnterGame += OnLaunch;
    }

    protected override void Unsubscribe()
    {
        Event.EnterGame -= OnLaunch;
    }

    private void OnLaunch() => AddProgress(1);
}