using UnityEngine;

/// <summary>
/// dashes in a straight line locked to player's position at spawn
/// </summary>
[RequireComponent(typeof(Enemy))]
public class EnemySharkMovement : MonoBehaviour
{
    public SpriteRenderer spriteToFlip;
    public float speed = 1f;
    public Vector3 direction;

    public Vector3 moveVector;
    [SerializeField] private float offScreenDespawnDelay = 1.5f;
    [SerializeField] private float maxLifetime = 18f;

    private Enemy enemy;
    private bool initialized;
    private bool hasBeenVisible;
    private float offScreenTimer;
    private float lifeTimer;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        initialized = false;
        hasBeenVisible = false;
        offScreenTimer = 0f;
        lifeTimer = 0f;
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

        // Despawn sharks that swam past the screen so they don't cap spawners or hang boss arrival
        lifeTimer += Time.deltaTime;
        if (enemy != null && enemy.isVisible)
        {
            hasBeenVisible = true;
            offScreenTimer = 0f;
        }
        else if (hasBeenVisible)
        {
            offScreenTimer += Time.deltaTime;
        }

        if (offScreenTimer >= offScreenDespawnDelay || lifeTimer >= maxLifetime)
        {
            gameObject.SetActive(false);
        }
    }
}