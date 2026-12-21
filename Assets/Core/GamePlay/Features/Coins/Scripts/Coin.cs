using System;
using System.Collections.Generic;
using Ami.BroAudio;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// world coin pickup; awards cost, plays ui fly-in and returns to pool
/// </summary>
public class Coin : MonoBehaviour
{
    public Poolable toUiMovePrefab;
    public Rigidbody2D rb;
    public SoundID coinPickupSound;
    
    public static readonly LinkedList<Coin> ActiveCoins = new(); // new comes in at tail, oldest at head
    // reused node for O(1) remove without alloc on respawn
    private LinkedListNode<Coin> listNode;
    // bumped on each spawn so magnets tell a respawned coin from the old one
    public int SpawnVersion { get; private set; }

    // clears list when entering play mode without domain reload
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        ActiveCoins.Clear();
    }

    private void OnEnable()
    {
        SpawnVersion++;
        magnetLinesStickForce = Vector3.zero;
        if (listNode == null)
        {
            listNode = ActiveCoins.AddLast(this);
        }
        else if (listNode.List == null)
        {
            ActiveCoins.AddLast(listNode);
        }

        while (ActiveCoins.Count > 300) // max amount of coins in one time in the world
        {
            var oldest = ActiveCoins.First?.Value;
            if (oldest == null)
            {
                ActiveCoins.RemoveFirst();
                continue;
            }
            if (oldest == this) break;
            oldest.Disable();
        }
    }

    private void OnDisable()
    {
        if (listNode != null && listNode.List == ActiveCoins)
        {
            ActiveCoins.Remove(listNode);
        }
        magnetLinesStickForce = Vector3.zero;
    }

    [Button]
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (player == null)
        {
            return;
        }

        if (other == null) //from button
        {
            other = player.GetComponent<Collider2D>();
        }

        if (other == null || other.gameObject != player.gameObject)
        {
            return;
        }

        toUiMovePrefab.InstantiateFromPool(transform.position);
        EarnUserMoney(cost);
        gameObject.SetActive(false);
        if (coinPickupSound.IsValid())
        {
            BroAudio.Play(coinPickupSound, transform.position);
        }
    }


    [HideInInspector] public int cost; //set when dropped from dropper
    // smoothed sideways pull kept per coin so magnet lines move steadily
    [HideInInspector] public Vector3 magnetLinesStickForce;
}