using System;
using UnityEngine;

[CreateAssetMenu]
public class AchievementDefinition : ScriptableObject
{
    [Header("Identity")] public string Id;
    public string Title;
    [TextArea] public string Description;

    [Header("Progress")] public bool IsIncremental;
    public int Target = 1;

    [Header("Reward")] public int rewardStartCoins = 20;
    public int rarity;//0 1 2  mid high legendary

    // Инъекции из менеджера
    protected IPlatformAchievements platform;
    protected Func<string, AchievementState> getState;
    protected Action save;

    private bool _subscribed;

    public AchievementState State => getState(Id);
    public float GetProgressNormalized => (float)State.progress / Target;

    public virtual void Init(IPlatformAchievements platform,
        Func<string, AchievementState> getState,
        Action save)
    {
        this.platform = platform;
        this.getState = getState;
        this.save = save;

        if (State.unlocked == false && !_subscribed)
        {
            Subscribe();
            _subscribed = true;
        }
    }

    public virtual void Dispose()
    {
        if (_subscribed)
        {
            Unsubscribe();
            _subscribed = false;
        }
    }

    protected virtual void Subscribe(){}

    protected virtual void Unsubscribe()
    {
    }

    protected void Unlock()
    {
        var s = getState(Id);
        if (s.unlocked) return;

        s.unlocked = true;
        platform.SetUnlocked(Id);
        platform.Flush(); // Steam: покажет нотификацию после StoreStats
        save();
        newAchievementsTracker.AddUnlocked(this);
    }

    protected void AddProgress(int delta)
    {
        if (delta == 0) return;
        var s = getState(Id);
        if (s.unlocked) return;

        s.progress += delta;
        if (s.progress >= Target)
        {
            s.progress = Target;
            Unlock();
        }
        else
        {
            if (IsIncremental)
            {
                platform.SetProgress(Id, s.progress, Target);
            }

            save();
        }
    }
}