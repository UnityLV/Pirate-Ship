using System;
using Ami.BroAudio;
using Ami.BroAudio.Runtime;
using UnityEngine;
using static Event;

public class SoundFromEvents : MonoBehaviour
{
    public SoundID bossArrive;
    public SoundID bossBattleStarted;
    public SoundID bossKilled;
    public SoundID bossStateChanges;

    public SoundID itemBought;
    public SoundID itemSold;

    public SoundID gameStarted;
    public SoundID menu;
    public SoundID gameplayBackground;


    private void OnEnable()
    {
        BroAudio.LoadAllAssetsAsync(bossArrive);

        var bgm = gameplayBackground.Play().AsBGM();
        bgm.SetTransition(Transition.CrossFade, 0.2f);

        BossArriving += OnBossArriving;
        BossBattleStarted += OnBossBattleStarted;
        BossKilled += OnBossKilled;
        BossStageChanges += OnBossStageChanges;

        ItemBought += OnItemBought;
        ItemSold += OnTimeSold;

        ExitingMenu += OnExitMenu;
        EnteringMenu += OnEnterMenu;
    }

    private void OnDisable()
    {
        BossArriving -= OnBossArriving;
        BossBattleStarted -= OnBossBattleStarted;
        BossKilled -= OnBossKilled;
        BossStageChanges -= OnBossStageChanges;

        ItemBought -= OnItemBought;
        ItemSold -= OnTimeSold;

        ExitingMenu -= OnExitMenu;
        EnteringMenu -= OnEnterMenu;
    }

    private void OnExitMenu()
    {
        BroAudio.Stop(menu);
        MusicPlayer.CurrentBGMPlayer?.UnPause(0.2f);
    }

    private void OnEnterMenu()
    {
        BroAudio.Play(menu);
        MusicPlayer.CurrentBGMPlayer?.Pause(0.2f);
    }

    private void OnTimeSold()
    {
        itemSold.Play();
    }

    private void OnItemBought(int obj)
    {
        itemBought.Play();
    }

    private void OnBossStageChanges()
    {
        bossStateChanges.Play();
    }

    private void OnBossKilled(int obj)
    {
        BroAudio.Stop(bossArrive);
        bossKilled.Play();
        bossKilled.OnStopPlaying(() =>
        {
            if (this == null || !isActiveAndEnabled) return;
            var bgm = gameplayBackground.Play().AsBGM();
            bgm.SetTransition(Transition.CrossFade, 0.2f);
        }, destroyCancellationToken);
    }

    private void OnBossBattleStarted(int bossIndex)
    {
        bossBattleStarted.Play();
    }

    private void OnBossArriving()
    {
        bossArrive.Play();
    }
}