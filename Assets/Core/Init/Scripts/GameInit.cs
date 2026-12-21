using System;
using Ami.BroAudio;
using Ami.BroAudio.Runtime;
using UnityEngine;


/// <summary>
/// boot entry point: initializes audio, frame rate cap, saved progress and mixer volumes
/// </summary>
public class GameInit : MonoBehaviour
{
    private void Start()
    {
#if BroAudio_InitManually
        SoundManager.Init();
#endif
        Application.targetFrameRate = 60;
        UserData.LoadProgress();
        MixerSettings.ApplySavedBroAudioVolumes();
    }
}