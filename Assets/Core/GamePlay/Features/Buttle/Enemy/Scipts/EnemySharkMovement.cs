using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemySharkMovement : MonoBehaviour
{
    public float speed = 1f;
    public Vector3 direction;

    public Vector3 moveVector;
    private void Start()
    {
        if (player == null)
        {
            return;
        }
        direction = (player.position - transform.position).normalized;
        moveVector = direction * speed;
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        transform.position += moveVector * Time.deltaTime;
        bool faceRight = direction.x > 0;
        transform.localScale = new Vector3(faceRight ? -1 : 1, 1, 1);
    }
}