using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class WorldDragElementProvider : MonoBehaviour
{
    [Button]
    public void EnableDrag()
    {
        if (GetComponent<GraphicRaycaster>() == null)
        {
            gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    [Button]
    public void DisableDrag()
    {
        var raycaster = GetComponent<GraphicRaycaster>();
        if (raycaster != null) Destroy(raycaster);
        var canvas = GetComponent<Canvas>();
        if (canvas != null) Destroy(canvas);
    }
}