using UnityEngine;

/// <summary>
/// counts active instances per integer Id in a static array for spawn caps
/// </summary>
public class AliveInstanceCounter : MonoBehaviour
{
    public int Id;
    private static int[] counter = new int[10];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        counter = new int[10];
    }

    private void EnsureCapacity(int id)
    {
        if (id < 0) return;
        if (id >= counter.Length)
        {
            System.Array.Resize(ref counter, id + 1);
        }
    }

    private void OnEnable()
    {
        if (Id < 0) return;
        EnsureCapacity(Id);
        counter[Id]++;
    }

    private void OnDisable()
    {
        if (Id < 0 || Id >= counter.Length) return;
        counter[Id] = Mathf.Max(0, counter[Id] - 1);
    }

    public static int Count(int id)
    {
        if (id < 0 || id >= counter.Length) return 0;
        return counter[id];
    }
}