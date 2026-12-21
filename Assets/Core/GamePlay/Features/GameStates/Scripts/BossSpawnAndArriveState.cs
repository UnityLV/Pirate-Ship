using System.Linq;
using Core.GamePlay.Features.Tools.Scripts;
using DG.Tweening;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// spawns boss disabled, pans camera to show it arriving, fires a teaser shot, then hands over to battle
/// </summary>
public class BossSpawnAndArriveState : StateBase<string>
{
    private Tween bossMoveTween;
    private Sequence cameraSequence;
    private bool restoreCamerasOnExit;
    private bool joystickCameraWasEnabled;
    private bool directCameraWasEnabled;
    private bool exited;

    public BossSpawnAndArriveState() : base(true)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("BossSpawnAndArriveState OnEnter");
        exited = false;
        restoreCamerasOnExit = false;

        Boss boss = CreateBossInPassiveState();
        if (boss == null)
        {
            fsm.StateCanExit();
            return;
        }

        Vector3 arrivePosition = CalculateBossArrivePosition(boss);
        float arriveTime = 4f;

        bossMoveTween = boss.transform.DOMove(arrivePosition, arriveTime)
            .OnComplete(TryExit)
            .OnKill(() =>
            {
                if (!exited) TryExit();
            })
            .SetUpdate(false)
            .SetEase(Ease.Linear)
            .SetLink(boss.gameObject);

        Camera cam = Camera.main;
        if (cam != null && joysticCamera != null && directCamera != null)
        {
            joystickCameraWasEnabled = joysticCamera.enabled;
            directCameraWasEnabled = directCamera.enabled;
            restoreCamerasOnExit = true;

            joysticCamera.enabled = false;
            directCamera.enabled = false;

            Vector3 originalPos = cam.transform.position;
            Vector3 bossCameraPos = arrivePosition + new Vector3(0, -14, -10);
            cameraSequence = DOTween.Sequence().SetUpdate(false);
            float time = Mathf.Max(0.1f, Vector2.Distance(originalPos, bossCameraPos) / 20f);
            cameraSequence.Append(cam.transform.DOMove(bossCameraPos, 3f).SetEase(Ease.Linear));
            cameraSequence.AppendCallback(() =>
            {
                if (boss == null) return;
                var firstShooting = boss.GetComponentsInChildren<Shooting>(true)
                    .OrderBy(s => s.ballsInOneShoot)
                    .FirstOrDefault();
                if (firstShooting != null) firstShooting.Shoot();
            });
            cameraSequence.AppendInterval(0.6f);
            cameraSequence.Append(DOTween.To(
                () => cam != null ? cam.transform.position : originalPos,
                v => { if (cam != null) cam.transform.position = v; },
                originalPos,
                time));
            cameraSequence.AppendCallback(RestoreCameras);
        }

        Event.BossArriving?.Invoke();
    }

    // prevents double StateCanExit when tween completes and gets killed
    private void TryExit()
    {
        if (exited) return;
        exited = true;
        fsm.StateCanExit();
    }

    private void RestoreCameras()
    {
        if (!restoreCamerasOnExit) return;
        restoreCamerasOnExit = false;
        if (joysticCamera != null) joysticCamera.enabled = joystickCameraWasEnabled;
        if (directCamera != null) directCamera.enabled = directCameraWasEnabled;
    }

    private Boss CreateBossInPassiveState()
    {
        Boss boss = bossSpawner.Spawn();
        if (boss != null)
        {
            boss.DisableAllComponents();
        }
        return boss;
    }

    public override void OnExit()
    {
        exited = true;
        bossMoveTween?.Kill();
        bossMoveTween = null;
        cameraSequence?.Kill();
        cameraSequence = null;
        RestoreCameras();
        Debug.Log("BossSpawnAndArriveState OnExit");
    }

    private Vector3 CalculateBossArrivePosition(Boss boss)
    {
        return boss.transform.position + Vector3.down * 6f;
    }
}