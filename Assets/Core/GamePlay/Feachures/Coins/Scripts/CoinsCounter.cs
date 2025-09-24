using System;
using UnityEngine;

public class CoinsCounter : MonoBehaviour
{
    public int coins;

    private void Awake()
    {
        Linker.coinsCounter = this;
        coins = 0;
    }
}