using System;
using System.Collections.Generic;
using Ami.BroAudio;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public Poolable toUiMovePrefab;
    public Rigidbody2D rb;
    public SoundID coinPickupSound;
    
    public static readonly Queue<Coin> DespawnQueue = new(); //new comes in, old comes out

    private void OnEnable()
    {
        DespawnQueue.Enqueue(this);
        if (DespawnQueue.Count > 300)//max amount of coins in one time in the world
        {
            DespawnQueue.Peek().Disable();
        }
    }

    private void OnDisable()
    {
        DespawnQueue.TryDequeue(out var _);
    }

    [Button]
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) //from button
        {
            other = player.GetComponent<Collider2D>();
        }

        if (other.gameObject != player.gameObject)
        {
            return;
        }

        toUiMovePrefab.InstantiateFromPool(transform.position);
        AddUserMoney(cost);
        gameObject.SetActive(false);
        BroAudio.Play(coinPickupSound, transform.position);
    }


    [HideInInspector] public int cost; //set when dropped from dropper
    [HideInInspector] public Vector3 magnetLinesStickForce;
}