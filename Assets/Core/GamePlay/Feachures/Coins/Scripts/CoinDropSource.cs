using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public class CoinDropSource : MonoBehaviour
{
    public int toDrop;
    public CoinConfig[] coins;
    private bool isExitingPlayMode = false;
    
    // Этот метод вызывается, когда компонент включается
    void OnEnable()
    {
#if UNITY_EDITOR
        // Подписываемся на событие только в редакторе
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
#endif
    }

    // Этот метод вызывается, когда компонент отключается
    void OnDisable()
    {
#if UNITY_EDITOR
        // Отписываемся от события, чтобы избежать утечек памяти
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
#endif
    }
#if UNITY_EDITOR
    // Этот метод будет вызван при каждом изменении состояния режима игры
    private void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        // Проверяем, что состояние изменилось с Playing на Editor
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            isExitingPlayMode = true;
        }
    }
#endif
    private void OnDestroy()
    {
        
#if UNITY_EDITOR
        if (isExitingPlayMode)
        {
            return;
        }
#endif
        int leftToDrop = toDrop;
        while (leftToDrop > 0)
        {
            CoinConfig? maxCost = coins.OrderByDescending(c => c.cost).FirstOrDefault(c => c.cost <= leftToDrop);
            if (maxCost == null)
            {
                Debug.LogError("No coin can be dropped for the remaining amount: " + leftToDrop);
                break;
            }

            Coin? coin = Instantiate(maxCost.prefab, transform.position, Quaternion.identity);
            coin.cost = maxCost.cost;
            leftToDrop -= maxCost.cost;
            
            coin.GetComponent<Rigidbody2D>().AddForce(Random.insideUnitCircle * 9, ForceMode2D.Impulse);
        }
    }
}