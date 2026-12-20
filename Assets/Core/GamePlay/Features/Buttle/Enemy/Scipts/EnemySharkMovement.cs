using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemySharkMovement : MonoBehaviour
{
    public SpriteRenderer spriteToFlip;
    public float speed = 1f;
    public Vector3 direction;

    public Vector3 moveVector;
    private bool initialized;

    private void OnEnable()
    {
        initialized = false;
        direction = Vector3.zero;
        moveVector = Vector3.zero;
        TryInitialize();
    }

    private void TryInitialize()
    {
        if (initialized || player == null) return;
        direction = (player.position - transform.position).normalized;
        moveVector = direction * speed;
        initialized = true;

        if (spriteToFlip != null)
        {
            bool faceRight = direction.x > 0;
            Vector3 scale = spriteToFlip.transform.localScale;
            spriteToFlip.transform.localScale = new Vector3(Mathf.Abs(scale.x) * (faceRight ? 1 : -1), scale.y, scale.z);
        }
    }

    private void Update()
    {
        if (!initialized)
        {
            TryInitialize();
            if (!initialized) return;
        }

        transform.position += moveVector * Time.deltaTime;
    }
}