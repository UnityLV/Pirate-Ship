using System;
using Ami.BroAudio;
using Ami.BroAudio.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Event;

/// <summary>
/// routes gameplay, menu and boss events to BroAudio music/SFX with crossfades and death/unload cleanup
/// </summary>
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

    private bool isBossMusicActive;
    private bool isPlayerDead;
    private bool isMenuOpen;

    private void OnEnable()
    {
        isBossMusicActive = false;
        isPlayerDead = false;
        isMenuOpen = false;

        if (bossArrive.IsValid())
        {
            BroAudio.LoadAllAssetsAsync(bossArrive);
        }

        PlayBackgroundMusic(0.2f);

        BeforeSceneUnload += OnBeforeSceneUnload;

        BossArriving += OnBossArriving;
        BossBattleStarted += OnBossBattleStarted;
        BossKilled += OnBossKilled;
        BossStageChanges += OnBossStageChanges;
        PlayerDead += OnPlayerDead;

        ItemBought += OnItemBought;
        ItemSold += OnTimeSold;

        ExitingMenu += OnExitMenu;
        EnteringMenu += OnEnterMenu;
    }

    private void OnBeforeSceneUnload(Scene scene)
    {
        if (scene != gameObject.scene) return;
        StopSceneAudio();
        if (gameplayBackground.IsValid()) BroAudio.Stop(gameplayBackground, 0.3f);
    }

    private void OnDisable()
    {
        BeforeSceneUnload -= OnBeforeSceneUnload;

        BossArriving -= OnBossArriving;
        BossBattleStarted -= OnBossBattleStarted;
        BossKilled -= OnBossKilled;
        BossStageChanges -= OnBossStageChanges;
        PlayerDead -= OnPlayerDead;

        ItemBought -= OnItemBought;
        ItemSold -= OnTimeSold;

        ExitingMenu -= OnExitMenu;
        EnteringMenu -= OnEnterMenu;

        if (!this.IsAliveInGameplay()) return;
        StopSceneAudio();
    }

    private void StopSceneAudio()
    {
        if (menu.IsValid()) BroAudio.Stop(menu);
        if (bossArrive.IsValid()) BroAudio.Stop(bossArrive);
        if (bossBattleStarted.IsValid()) BroAudio.Stop(bossBattleStarted);
    }

    private void PlayBackgroundMusic(float crossFade)
    {
        if (!gameplayBackground.IsValid() || isPlayerDead) return;
        var bgm = gameplayBackground.Play().AsBGM();
        bgm.SetTransition(Transition.CrossFade, crossFade);
    }

    private void OnPlayerDead()
    {
        isPlayerDead = true;
        isBossMusicActive = false;
        if (bossArrive.IsValid()) BroAudio.Stop(bossArrive, 0.5f);
        if (bossBattleStarted.IsValid()) BroAudio.Stop(bossBattleStarted);
        if (gameplayBackground.IsValid()) BroAudio.Stop(gameplayBackground, 0.5f);
        if (menu.IsValid()) BroAudio.Stop(menu, 0.3f);
    }

    private void OnExitMenu()
    {
        isMenuOpen = false;
        if (menu.IsValid()) BroAudio.Stop(menu);
        if (!isPlayerDead)
        {
            MusicPlayer.CurrentBGMPlayer?.UnPause(0.2f);
        }
    }

    private void OnEnterMenu()
    {
        isMenuOpen = true;
        MusicPlayer.CurrentBGMPlayer?.Pause(0.2f);
        if (menu.IsValid() && !isPlayerDead)
        {
            BroAudio.Play(menu);
        }
    }

    private void OnTimeSold()
    {
        if (itemSold.IsValid()) itemSold.Play();
    }

    private void OnItemBought(int obj)
    {
        if (itemBought.IsValid()) itemBought.Play();
    }

    private void OnBossStageChanges()
    {
        if (bossStateChanges.IsValid()) bossStateChanges.Play();
    }

    private void OnBossKilled(int obj)
    {
        isBossMusicActive = false;
        if (bossArrive.IsValid()) BroAudio.Stop(bossArrive, 0.4f);
        if (bossBattleStarted.IsValid()) BroAudio.Stop(bossBattleStarted);

        if (bossKilled.IsValid())
        {
            bossKilled.Play();
            bossKilled.OnStopPlaying(() =>
            {
                if (this == null || !isActiveAndEnabled || isPlayerDead || isBossMusicActive) return;
                PlayBackgroundMusic(0.3f);
                if (isMenuOpen)
                {
                    MusicPlayer.CurrentBGMPlayer?.Pause(0.1f);
                }
            }, destroyCancellationToken);
        }
        else if (!isPlayerDead)
        {
            PlayBackgroundMusic(0.3f);
        }
    }

    private void OnBossBattleStarted(int bossIndex)
    {
        if (bossBattleStarted.IsValid()) bossBattleStarted.Play();
    }

    private void OnBossArriving()
    {
        if (isPlayerDead) return;
        isBossMusicActive = true;
        if (bossArrive.IsValid())
        {
            var bossBgm = bossArrive.Play().AsBGM();
            bossBgm.SetTransition(Transition.CrossFade, 0.4f);
        }
    }
}