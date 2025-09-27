using UnityEngine;

public class DestroyAfterSeconds : MonoBehaviour
{
     public float seconds;
     private void Start()
     {
         Invoke(nameof(Remove), seconds);
     }

     private void Remove()
     {
         if (TryGetComponent(out Enemy enemy))
         {
             if (enemy.isVisible)
             {
                 Invoke(nameof(Remove), 1);
                 return;
             }
         }
         
         if (TryGetComponent(out CoinDropSource source))
         {
             source.toDrop = 0;
         }  
         if (TryGetComponent(out EnemyKilledSignal killed))
         {
             killed.ShouldTrigger = false;
         }
         
         Destroy(gameObject);
     }
}
