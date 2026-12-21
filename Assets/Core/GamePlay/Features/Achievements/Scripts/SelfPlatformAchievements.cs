/// <summary>
/// no-op backend for standalone builds without an external platform SDK
/// </summary>
public class SelfPlatformAchievements : IPlatformAchievements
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