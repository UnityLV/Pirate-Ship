using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Applies a crisp procedural red "X" cursor on desktop/editor to match Frantic Frigates
/// across menus, shop, medals, game over, and gameplay. Automatically skipped on mobile.
/// </summary>
public class FranticCursor : MonoBehaviour
{
    private static FranticCursor instance;
    private Texture2D cursorTexture;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Application.isMobilePlatform || Mouse.current == null) return;
        if (instance != null) return;
        var go = new GameObject("[Runtime] FranticCursor");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<FranticCursor>();
    }

    private void OnEnable()
    {
        if (Application.isMobilePlatform) return;
        EnsureTexture();
        Cursor.SetCursor(cursorTexture, new Vector2(16f, 16f), CursorMode.Auto);
    }

    private void OnDisable()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void OnDestroy()
    {
        if (cursorTexture != null)
        {
            Destroy(cursorTexture);
            cursorTexture = null;
        }
        if (instance == this) instance = null;
    }

    private void EnsureTexture()
    {
        if (cursorTexture != null) return;
        const int size = 32;
        cursorTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var fill = new Color32(215, 32, 32, 255);
        var edge = new Color32(105, 10, 10, 255);
        var clear = new Color32(0, 0, 0, 0);
        var pixels = new Color32[size * size];

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center.x;
                float dy = y - center.y;
                float radial = Mathf.Sqrt(dx * dx + dy * dy);

                // Distance to both 45-degree diagonals gives a bold pirate-map X
                float d1 = Mathf.Abs(dx - dy) * 0.70710678f;
                float d2 = Mathf.Abs(dx + dy) * 0.70710678f;
                float armDist = Mathf.Min(d1, d2);

                // Slightly tapered flare toward tips like Frantic Frigates' painted red X
                float halfWidth = Mathf.Lerp(2.4f, 4.1f, Mathf.Clamp01(radial / 12f));
                bool inCross = radial <= 12.5f && armDist <= halfWidth + 1.15f;
                if (!inCross)
                {
                    pixels[y * size + x] = clear;
                    continue;
                }

                bool isCore = radial <= 11.4f && armDist <= halfWidth;
                pixels[y * size + x] = isCore ? fill : edge;
            }
        }

        cursorTexture.SetPixels32(pixels);
        cursorTexture.Apply(false, false);
    }
}
