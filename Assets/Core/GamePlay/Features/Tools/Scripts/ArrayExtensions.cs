namespace Core.GamePlay.Features.Tools.Scripts;

public static class ArrayExtensions
{
    public static T Random<T>(this T[] arr)
    {
        if (arr == null)
        {
            return (default);
        }
        return arr[UnityEngine.Random.Range(0, arr.Length)];
    }

}