using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class CoinsDebug : MonoBehaviour
{
    public Coin coinPrefab;
    public float spawnInterval = 2f;
    public float distance = 10;
    private float timer;
    public bool edge = true;


    [Button]
    public void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
    }
    
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        Vector2 spawnPoint = (Vector2)transform.position + ( edge ? Random.insideUnitCircle.normalized * distance : Random.insideUnitCircle * distance);
        Instantiate(coinPrefab, spawnPoint, Quaternion.identity);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distance);
    }
}