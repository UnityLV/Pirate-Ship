using UnityEngine;

public class CanonLevelsSystem : MonoBehaviour
{
    public GameObject[] levels;

    public void SetLevel(int level)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].SetActive(i == level - 1);
        }
    }
}