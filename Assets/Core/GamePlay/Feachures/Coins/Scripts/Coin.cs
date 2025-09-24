using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [HideInInspector] public int cost;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
    }
}