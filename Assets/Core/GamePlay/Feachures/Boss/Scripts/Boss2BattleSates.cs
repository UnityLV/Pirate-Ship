using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Boss2BattleSates : MonoBehaviour
{
    public AnimationCurve expandRings;
    
    public Boss2Rings rings;
    public Shooting shooting;
    private WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();

    private IEnumerator Start()
    {
        rings.Activate();
        while (true)
        {
            //state attacking
            shooting.enabled = false;

            yield return new WaitForSeconds(3f);
            //state rings big
            shooting.enabled = false;

            float originalRadius = rings.radius;
            float radiusFinal = originalRadius * 4;

            float transitionSeconds = 7;
            float t = 0;
            //expand rings
            while (t < 1)
            {
                rings.radius = Mathf.LerpUnclamped(originalRadius, radiusFinal, expandRings.Evaluate(t));
                t += Time.deltaTime / transitionSeconds;
                yield return waitForEndOfFrame;
            }

            //stay expanded rings
            yield return new WaitForSeconds(1f);
            t = 0;
            //shrink rings
            while (t < 1)
            {
                rings.radius = Mathf.LerpUnclamped(radiusFinal, originalRadius, expandRings.Evaluate(t));
                t += Time.deltaTime / transitionSeconds;
                yield return waitForEndOfFrame;
            }
        }
    }
}