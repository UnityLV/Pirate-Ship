using UnityEngine;

// Играй 10 минут (600 секунд)
[CreateAssetMenu(menuName = "Achievements/Play Time 10 Min")]
public class PlayTime10MinAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        Target = 600; // 10 минут
        Event.EverySecond += OnTick;
    }


    protected override void Unsubscribe()
    {
        Event.EverySecond -= OnTick;
    }


    private void OnTick()
    {
        AddProgress(1);
    }
}