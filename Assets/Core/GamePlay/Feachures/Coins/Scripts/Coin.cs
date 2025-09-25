using System;
using Unity.VisualScripting;
using UnityEditor.Experimental;
using UnityEngine;
using UnityEngine.Serialization;

public class Coin : MonoBehaviour
{
    [HideInInspector] public int cost;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject != player.gameObject)
        {
            return;
        }

        coinsCounter.coins += cost;
        Destroy(gameObject);
    }

    [HideInInspector] public Vector3 magnetLinesStickForce;
}