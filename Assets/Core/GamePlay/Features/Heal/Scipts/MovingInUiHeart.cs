using System;
using System.Collections.Generic;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MovingInUiHeart : MonoBehaviour
{
    private float speed => 2750;
    private Vector3 endPos;

    private float distance2 = 0;
    public static readonly HashSet<MovingInUiHeart> active = new();

    private void Awake()
    {
        Event.EnteringMenu += DisableMy;
        Event.PlayerDead += DisableMy;
    }


    private async void OnEnable()
    {
        active.Add(this);
        distance2 = 0;
        await UniTask.NextFrame(destroyCancellationToken).SuppressCancellationThrow(); //не знаю почему, но в первом кадре инвалиндные данные о позиции

        endPos = (Vector2)healAnimation.GetEmptyHeartPosition();

        distance2 = Mathf.Abs(((Vector2)transform.localPosition - (Vector2)endPos).sqrMagnitude);
    }

    private void Update()
    {
        if (distance2 == 0)
        {
            return;
        }

        //beautiful movement
        float currentDistance2 = Mathf.Abs(((Vector2)transform.localPosition - (Vector2)endPos).sqrMagnitude);
        float t = 0; //t is 0 at start and end, and has peak at the middle
        float progress = currentDistance2 / distance2;
        if (progress > 0.5f)
        {
            progress = (0.5f) - (progress * (0.5f));
            
        }

        Vector2 offset = Vector2.Perpendicular((Vector2)endPos - (Vector2)transform.localPosition);

        offset = offset.normalized * (progress * -Mathf.Abs((Mathf.Sin(distance2 * 2) * 2500)));
        offset.x *= 2;
     
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, endPos + (Vector3)offset, (Time.deltaTime * speed));
        if (transform.localPosition == endPos)
        {
            DisableMy();
        }
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    private void OnDestroy()
    {
        Event.EnteringMenu -= DisableMy;
        Event.PlayerDead -= DisableMy;
    }

    private void DisableMy()
    {
        playerHelath.Heal(1);
        this.Disable();
    }
}