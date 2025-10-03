using UnityEngine;



#region Event Bus

#endregion

#region Platform Abstraction

public interface IPlatformAchievements
{
    void Initialize();
    void SetUnlocked(string id);
    void SetProgress(string id, int current, int target); // инкрементальные
    void Flush(); // коммит (например, Steam StoreStats)
}

public class EmptyPlatformAchievements : IPlatformAchievements
{
    public void Initialize()
    {
    }

    public void SetUnlocked(string id)
    {
    }

    public void SetProgress(string id, int current, int target)
    {
    }

    public void Flush()
    {
    }
}

// Для Steamworks используйте соответствующий плагин; вызовы ниже оставлены как комментарии
public class SteamPlatformAchievements : IPlatformAchievements
{
    private bool ready = false;

    public void Initialize()
    {
        // Пример: SteamUserStats.RequestCurrentStats(); подписаться на коллбек и выставить ready = true
        ready = true;
    }

    public void SetUnlocked(string id)
    {
        if (!ready) return;
        // SteamUserStats.SetAchievement(id);
    }

    public void SetProgress(string id, int current, int target)
    {
        if (!ready) return;
        // SteamUserStats.IndicateAchievementProgress(id, (uint)current, (uint)target);
    }

    public void Flush()
    {
        if (!ready) return;
        // Важно вызывать не слишком часто: в безопасные моменты (конец раунда, загрузка сцены)
        // SteamUserStats.StoreStats();
    }
}

// Для Google Play Games используйте официальный плагин; ниже — примерная обёртка
public class GooglePlayPlatformAchievements : IPlatformAchievements
{
    public void Initialize()
    {
        // Авторизация PGS, подготовка Social/PlayGamesPlatform
    }

    public void SetUnlocked(string id)
    {
        // Social.ReportProgress(id, 100.0f, success => {});
    }

    public void SetProgress(string id, int current, int target)
    {
        // Рекомендуется инкрементировать шагами:
        // var steps = deltaSteps;
        // PlayGamesPlatform.Instance.IncrementAchievement(id, steps, success => {});
    }

    public void Flush()
    {
        // Обычно не требуется — SDK пушит сама
    }
}

#endregion

#region Core Model

#endregion


#region Concrete Achievements

// Убей босса 1 без получения урона

#endregion
