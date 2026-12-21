using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Complete Loop")]
public class CompleteLoopAchievement : AchievementDefinition
{
    [Min(1)] public int targetLoop = 1;

    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        Event.LoopCompleted += OnLoopCompleted;
    }

    protected override void Unsubscribe()
    {
        Event.LoopCompleted -= OnLoopCompleted;
    }

    private void OnLoopCompleted(int completedLoop)
    {
        if (completedLoop >= targetLoop)
        {
            Unlock();
        }
    }
}
