using UnityEngine;

public class Enemy : MonoBehaviour
{
    public bool isVisible = false;


    private void OnEnable()
    {
        enemyCollection.FuckMe(this);
    }

    private void OnDisable()
    {
        enemyCollection.ForgetMe(this);
    }
}