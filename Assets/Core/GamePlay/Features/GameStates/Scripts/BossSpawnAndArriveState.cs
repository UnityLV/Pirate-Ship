using System.Linq;
using Core.GamePlay.Features.Tools.Scripts;
using DG.Tweening;
using UnityEngine;
using UnityHFSM;

public class BossSpawnAndArriveState : StateBase<string>
{
    public BossSpawnAndArriveState() : base(true)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("BossSpawnAndArriveState OnEnter");

        Boss boss = CreateBossInPassiveState();
        Vector3 arrivePosition = CalculateBossArrivePosition(boss);
        float arriveTime = 4;


        //move boss
        boss.transform.DOMove(arrivePosition, arriveTime)
            .OnKill(() => { fsm.StateCanExit(); })
            .OnComplete(() => { fsm.StateCanExit(); })
            .SetUpdate(false)
            .SetEase(Ease.Linear);

        //move camera
        bool joystickCameraWasEnabled = joysticCamera.enabled;
        bool directCameraWasEnabled = directCamera.enabled;

        joysticCamera.enabled = false;
        directCamera.enabled = false;
        Vector3 originalPos = Camera.main.transform.position;
        Vector3 bossCameraPos = boss.transform.position + new Vector3(0, -20, -10);
        Sequence sequence = DOTween.Sequence();
        float time = Vector2.Distance(originalPos, bossCameraPos) / 20;
        sequence.Append(Camera.main.transform.DOMove(bossCameraPos, 3)
            .SetEase(Ease.Linear));
        sequence.AppendCallback(() =>
        {
            boss.GetComponentsInChildren<Shooting>(true).OrderBy(s => s.ballsInOneShoot).First().Shoot();
        });
        sequence.AppendInterval(0.6f);
        sequence.Append(DOTween.To(() => Camera.main.transform.position, v => Camera.main.transform.position = v, originalPos, time));
        sequence.AppendCallback(() =>
        {
            joysticCamera.enabled = joystickCameraWasEnabled;
            directCamera.enabled = directCameraWasEnabled;
        });


        Event.BossArriving?.Invoke();
    }

    private Boss CreateBossInPassiveState()
    {
        Boss boss = bossSpawner.Spawn();

        boss.DisableAllComponents();

        return boss;
    }


    public override void OnExit()
    {
        Debug.Log("BossSpawnAndArriveState OnExit");
    }

    private Vector3 CalculateBossArrivePosition(Boss boss)
    {
        return boss.transform.position + Vector3.down * (6);
    }
}