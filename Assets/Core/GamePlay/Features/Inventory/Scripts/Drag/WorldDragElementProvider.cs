using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class WorldDragElementProvider : MonoBehaviour
{
    [Button]
    public void EnableDrag()
    {
        gameObject.AddComponent<GraphicRaycaster>();
    }

    [Button]
    public void DisableDrag()
    {
        Destroy(gameObject.GetComponent<GraphicRaycaster>());
        Destroy(gameObject.GetComponent<Canvas>());
        gameObject.AddComponent<Transform>();
    }
}