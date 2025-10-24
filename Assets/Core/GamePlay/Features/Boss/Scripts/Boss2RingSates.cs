using System.Collections;
using DG.Tweening;
using UnityEngine;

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
            DOTween.To(() => rings.radius, v => rings.radius = v, radiusFinal, transitionSeconds).SetEase(expandRings)
                .SetUpdate(false);
            yield return new WaitForSeconds(transitionSeconds);

            //stay expanded rings
            float releaseTime = Time.realtimeSinceStartup + ringState - 1;
            float time = Time.realtimeSinceStartup;
            while (releaseTime < (time += Time.deltaTime) && (needToCloseRing == false))
            {
                yield return null;
            }

            ringShooting.enabled = false;

            yield return new WaitForSeconds(1);

            needToCloseRing = false;

            DOTween.To(() => rings.radius, v => rings.radius = v, originalRadius, transitionSeconds)
                .SetEase(expandRings).SetUpdate(false);
            yield return new WaitForSeconds(transitionSeconds);
        }
    }
}