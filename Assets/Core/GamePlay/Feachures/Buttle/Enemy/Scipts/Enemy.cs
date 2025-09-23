using System;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void OnEnable()
    {
        enemyCollection.FuckMe(this);
    }

    private void OnDisable()
    {
        enemyCollection.ForgetMe(this);
    }
}