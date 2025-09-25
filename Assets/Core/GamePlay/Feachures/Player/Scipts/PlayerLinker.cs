using UnityEngine;

public class PlayerLinker : MonoBehaviour
{
    private void Awake()
    {
        Linker.player = transform;
        Linker.playerRB = GetComponent<Rigidbody2D>();
    }
}
