using DG.Tweening;
using UnityEngine;

public class Boss2Rings : MonoBehaviour
{
    public int elements = 8;
    public float radius;
    public float ringDistance;
    public float ringOffcet;

    public Boss2Ring ring1;
    public Boss2Ring ring2;

    public void Activate()
    {
        float targetRadius = radius;
        radius = 0f;
        ring1.SpawnRing(elements, () => radius);
        ring2.SpawnRing(elements, () => radius + ringDistance, ringOffcet);
        DOTween.To(() => radius, x => radius = x, targetRadius, 1f).SetLink(gameObject);
    }

}