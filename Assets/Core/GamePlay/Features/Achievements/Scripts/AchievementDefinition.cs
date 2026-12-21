using System;
using UnityEngine;

/// <summary>
/// base ScriptableObject for an achievement; owns state, save and platform sync while subclasses only hook events
/// </summary>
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

    // prevents duplicate subscriptions and ensures unlock unsubscribes once
    private bool _subscribed;

    public AchievementState State => getState != null ? getState(Id) : new AchievementState();
    public float GetProgressNormalized => Target > 0 ? Mathf.Clamp01((float)State.progress / Target) : 0f;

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
        if (getState == null) return;
        var s = getState(Id);
        if (s.unlocked) return;

        s.unlocked = true;
        if (_subscribed)
        {
            Unsubscribe();
            _subscribed = false;
        }
        platform?.SetUnlocked(Id);
        platform?.Flush(); // Steam: покажет нотификацию после StoreStats
        save?.Invoke();
        if (newAchievementsTracker != null)
        {
            newAchievementsTracker.AddUnlocked(this);
        }
        Event.AchievementUnlocked?.Invoke(this);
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
                platform?.SetProgress(Id, s.progress, Target);
            }

            save?.Invoke();
        }
    }
}