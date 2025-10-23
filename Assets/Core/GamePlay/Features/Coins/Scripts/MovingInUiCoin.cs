using System;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;


//move to ui element with money and disable
public class MovingInUiCoin : MonoBehaviour
{
    private Vector3 direction;
    private float speed => 3950;

    private void Awake()
    {
        Event.EnteringMenu += DisableMy;
    }

    private async void OnEnable()
    {
        await UniTask.NextFrame(destroyCancellationToken).SuppressCancellationThrow();//не знаю почему, но в первом кадре инвалиндные данные о позиции
        direction = moneyText.transform.parent.localPosition - transform.localPosition;
    }

    private void Update()
    {

        transform.localPosition += (direction.normalized * (Time.deltaTime * speed));
        if ((transform.position - moneyText.transform.position).sqrMagnitude < speed / 20)
        {
            DisableMy();
        }
    }

    private void DisableMy()
    {
        this.Disable();
    }
}