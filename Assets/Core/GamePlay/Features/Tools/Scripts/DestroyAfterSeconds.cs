using UnityEngine;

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
