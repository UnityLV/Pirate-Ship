using UnityEngine;

public class Slot : MonoBehaviour
{
    public int index;

    private void OnValidate()
    {
        index = transform.GetSiblingIndex();
    }
}