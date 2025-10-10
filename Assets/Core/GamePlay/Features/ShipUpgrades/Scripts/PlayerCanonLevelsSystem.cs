using System;
using UnityEngine;

public class PlayerCanonLevelsSystem : MonoBehaviour
{
    public GameObject[] levels;

    public void SetLevel(int level)
    {
        level = Math.Min(level, levels.Length - 1);
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].SetActive(i == level - 1);
        }
    }
}