using UnityEngine;

// Играй 10 минут (600 секунд)
[CreateAssetMenu(menuName = "Achievements/Play Time 10 Min")]
public class PlayTime10MinAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        Target = 600; // 10 минут
        GameEventBus.OnEverySecond += OnTick;
    }


    protected override void Unsubscribe()
    {
        GameEventBus.OnEverySecond -= OnTick;
    }


    private void OnTick()
    {
        AddProgress(1);
    }
}