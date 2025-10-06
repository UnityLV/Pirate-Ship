using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemySharkMovement : MonoBehaviour
{
    public SpriteRenderer spriteToFlip;
    public float speed = 1f;
    public Vector3 direction;

    public Vector3 moveVector;
    private void OnEnable()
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

        float x = Mathf.Abs(spriteToFlip.transform.localScale.x);
        float y = spriteToFlip.transform.localScale.y;
        float z = spriteToFlip.transform.localScale.z;
        
        spriteToFlip.transform.localScale = Vector3.Scale(new Vector3(x,y,z), new Vector3(faceRight ? 1 : -1, 1, 1) ) ;

    }
}