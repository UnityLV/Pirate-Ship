using System;
using System.Linq;

#pragma warning disable CS8601
[Serializable]
public class UserData
{
    public int[] Equipped;
    public int ProgressionLevel;
    public static int MaxEquippedItems = 5;

    public int coins;
    public Action Updated;
    
    
    public bool UserHaveThisItem(int id)
    {
        return Equipped.Contains(id);
    }
}