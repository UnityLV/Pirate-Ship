using UnityEngine;


/// <summary>
/// detaches from parent on Start so it smoothly trails behind in world space, then self-destructs with parent
/// </summary>
public class SmoothFixedView : MonoBehaviour
{
    public float LerpSpeed = 5f;
    private GameObject originalParent;

    private void Start()
    {
        originalParent = transform.parent.gameObject;
        transform.SetParent(null);
    }

    void Update()
    {
        if (originalParent == null)
        {
            Destroy(gameObject);
            return;
        }
        transform.position =  Vector3.Lerp(transform.position, originalParent.transform.position, Time.deltaTime * LerpSpeed);
        transform.localScale = originalParent.transform.localScale;
    }
}
