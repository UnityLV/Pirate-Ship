using System;
using Unity.VisualScripting;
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
    private Camera camera;
    private Image image;
    private bool enabled;
    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        image = GetComponent<Image>();
        canvasRectTransform = (RectTransform)canvas.transform;
        camera = Camera.main;
        image.enabled = false;
    }
    
    private void OnDisable()
    {
        image.enabled = false;
        enabled = false;
    }

    void Update()
    {
        //look to chesk
        Vector2 position = GoldChest.Current.transform.position;
        Vector2 centerViewWorld = camera.transform.position;
        Vector2 direction = position - centerViewWorld;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));


        //stick to screen side (для Canvas в режиме Camera)

        // 1. Преобразуем World → Screen точки
        Vector2 playerScreen = camera.WorldToScreenPoint(centerViewWorld);
        Vector2 chestScreen = camera.WorldToScreenPoint(position);

        // 2. Screen direction
        Vector2 dirScreen = (chestScreen - playerScreen).normalized;

        // 3. Переведём центр Canvas в экранные (Screen) координаты
        Vector2 canvasCenterScreen = new Vector2(Screen.width, Screen.height) / 2f;

        // 4. Размеры Canvas (экранные)
        float a = canvasCenterScreen.x;
        float b = canvasCenterScreen.y;
        float theta = Mathf.Atan2(dirScreen.y, dirScreen.x);

        float t_x = a / Mathf.Abs(Mathf.Cos(theta));
        float t_y = b / Mathf.Abs(Mathf.Sin(theta));
        float t = Mathf.Min(t_x, t_y);

        Vector2 arrowScreenPos = canvasCenterScreen + dirScreen * (t * 0.9f);

        // 5. Переведём позицию в Canvas local space
        Vector2 arrowCanvasPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform, arrowScreenPos, camera, out arrowCanvasPos
        );

        // 6. Установим позицию стрелки внутри Canvas
        ((RectTransform)transform).anchoredPosition = arrowCanvasPos;
        
        if (enabled == false)
        {
            image.enabled = true;
            enabled = true;
        }
      
    }
}