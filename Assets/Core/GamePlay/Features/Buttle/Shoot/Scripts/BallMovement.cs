using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Vector2 direction;

    private void Update()
    {
        transform.Translate(direction * Time.deltaTime);
    }
    
    
}