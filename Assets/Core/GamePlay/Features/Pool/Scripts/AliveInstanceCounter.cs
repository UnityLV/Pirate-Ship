using UnityEngine;

public class AliveInstanceCounter : MonoBehaviour
{
    public int Id;
    private static int[] counter = new int[10];

    private void OnEnable()
    {
        counter[Id]++;
    }

    private void OnDisable()
    {
        counter[Id]++;
    }

    public static int Count(int id)
    {
        return counter[id];
    }
}