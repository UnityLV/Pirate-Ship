using UnityEngine;

/// <summary>
/// returns to pool (or destroys) after a delay; defers removal while an enemy is still visible
/// </summary>
public class DestroyAfterSeconds : MonoBehaviour
{
     public float seconds;
     private void OnEnable()
     {
         Invoke(nameof(Remove), seconds);
     }

     private void OnDisable()
     {
         CancelInvoke(nameof(Remove));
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

         if (TryGetComponent(out Poolable poolable))
         {
             poolable.ReturnToPool();
         }
         else
         {
             Destroy(gameObject);
         }
     }
}
