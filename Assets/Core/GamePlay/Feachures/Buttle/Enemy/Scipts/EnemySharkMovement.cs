using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemySharkMovement : MonoBehaviour
{
    public float speed = 1f;
    private Vector3 direction;

    private void Start()
    {
        if (player == null)
        {
            return;
        }
        direction = (player.position - transform.position).normalized;
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        transform.position += direction * speed * Time.deltaTime;
        bool faceRight = direction.x > 0;
        transform.localScale = new Vector3(faceRight ? -1 : 1, 1, 1);
    }
}