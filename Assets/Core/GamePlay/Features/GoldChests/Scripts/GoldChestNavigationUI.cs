using UnityEngine;
using UnityEngine.UI;


//there is target game object in a world 2d

//this is an image in camera view canvas
//with arrow pointing right x axis positive

//need to poin this object towards target game object
public class GoldChestNavigationUI : MonoBehaviour
{
    private Canvas canvas;
    private RectTransform canvasRectTransform;
    private Camera targetCamera;
    private Image image;
    private bool isArrowShown;
    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        image = GetComponent<Image>();
        canvasRectTransform = canvas != null ? (RectTransform)canvas.transform : null;
        targetCamera = Camera.main;
        if (image != null) image.enabled = false;
    }
    
    private void OnDisable()
    {
        if (image != null) image.enabled = false;
        isArrowShown = false;
    }

    void Update()
    {
        if (GoldChest.Current == null || canvasRectTransform == null)
        {
            if (isArrowShown && image != null)
            {
                image.enabled = false;
                isArrowShown = false;
            }
            return;
        }

        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null) return;

        //look to chest
        Vector2 position = GoldChest.Current.transform.position;
        Vector2 centerViewWorld = targetCamera.transform.position;
        Vector2 direction = position - centerViewWorld;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));

        // 1. Преобразуем World → Screen точки
        Vector2 playerScreen = targetCamera.WorldToScreenPoint(centerViewWorld);
        Vector2 chestScreen = targetCamera.WorldToScreenPoint(position);

        // 2. Screen direction
        Vector2 dirScreen = (chestScreen - playerScreen).normalized;
        if (dirScreen == Vector2.zero) return;

        // 3. Переведём центр Canvas в экранные (Screen) координаты
        Vector2 canvasCenterScreen = new Vector2(Screen.width, Screen.height) / 2f;

        // 4. Размеры Canvas (экранные)
        float a = canvasCenterScreen.x;
        float b = canvasCenterScreen.y;
        float theta = Mathf.Atan2(dirScreen.y, dirScreen.x);

        float cos = Mathf.Abs(Mathf.Cos(theta));
        float sin = Mathf.Abs(Mathf.Sin(theta));
        float t_x = cos > 0.0001f ? a / cos : float.PositiveInfinity;
        float t_y = sin > 0.0001f ? b / sin : float.PositiveInfinity;
        float t = Mathf.Min(t_x, t_y);

        Vector2 arrowScreenPos = canvasCenterScreen + dirScreen * (t * 0.9f);

        // 5. Переведём позицию в Canvas local space
        Camera uiCam = canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform, arrowScreenPos, uiCam, out Vector2 arrowCanvasPos
        );

        // 6. Установим позицию стрелки внутри Canvas
        ((RectTransform)transform).anchoredPosition = arrowCanvasPos;
        
        if (!isArrowShown)
        {
            if (image != null) image.enabled = true;
            isArrowShown = true;
        }
    }
}