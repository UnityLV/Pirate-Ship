using System;
using UnityEngine;

public class PlayerCanonLevelsSystem : MonoBehaviour
{
    public GameObject[] levels;

    public void SetLevel(int level)
    {
        if (levels == null || levels.Length == 0) return;
        level = Math.Clamp(level, 1, levels.Length);
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].SetActive(i == level - 1);
        }
    }
}