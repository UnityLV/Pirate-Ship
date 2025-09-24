using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public bool isVisible = false;


    private async void OnEnable()
    {
        try
        {
            while (enemyCollection == null)
            {
                await Awaitable.NextFrameAsync();
            }
            enemyCollection.FuckMe(this);
        }
        catch (Exception e)
        {
            throw; // TODO handle exception
        }
    }

    private void OnDisable()
    {
        enemyCollection.ForgetMe(this);
    }
}