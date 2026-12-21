using System.Collections;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// loops boss 2 between normal attack and expanded ring attack
/// </summary>
public class Boss2RingSates : MonoBehaviour
{
    public float attackState = 5;
    public float ringState = 3;

    public AnimationCurve expandRings;

    public Boss2Rings rings;
    public Shooting shooting;

    public Shooting ringShooting;
    public bool needToCloseRing; //used to close ring manualy

    private IEnumerator Start()
    {
        float originalRadius = rings.radius;
        float radiusFinal = originalRadius * 4;

        rings.Activate();


        float transitionSeconds = 7;

        while (true)
        {
            //state attacking
            shooting.enabled = true;
            ringShooting.enabled = false;

            yield return new WaitForSeconds(attackState);

            //state rings big
            shooting.enabled = false;
            ringShooting.enabled = true;
            DOTween.To(() => rings.radius, v => rings.radius = v, radiusFinal, transitionSeconds)
                .SetEase(expandRings)
                .SetUpdate(false)
                .SetLink(gameObject);
            yield return new WaitForSeconds(transitionSeconds);

            //stay expanded rings
            // loop lets needToCloseRing cut hold short; last 1s stops shooting first
            float holdDuration = Mathf.Max(0f, ringState - 1f);
            float elapsed = 0f;
            while (elapsed < holdDuration && !needToCloseRing)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            ringShooting.enabled = false;

            yield return new WaitForSeconds(1);

            needToCloseRing = false;

            DOTween.To(() => rings.radius, v => rings.radius = v, originalRadius, transitionSeconds)
                .SetEase(expandRings)
                .SetUpdate(false)
                .SetLink(gameObject);
            yield return new WaitForSeconds(transitionSeconds);
        }
    }
}