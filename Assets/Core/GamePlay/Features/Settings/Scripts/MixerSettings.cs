using Ami.BroAudio;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[Serializable]
public class AudioChannelSettings
{
    [Tooltip("Имя exposed параметра в AudioMixer (например: Music)")]
    public string parameterName;

    [Tooltip("Необязательный канал BroAudio (если None, определяется по имени параметра)")]
    public BroAudioType broAudioType = BroAudioType.None;
    
    [Tooltip("Слайдер для управления громкостью")]
    public Slider volumeSlider;
    
    [Tooltip("Тоггл для включения/выключения канала")]
    public Toggle muteToggle;
    
    [HideInInspector]
    public float savedVolume = 1f;
}

/// <summary>
/// syncs volume sliders and mute toggles with both AudioMixer and BroAudio, persisted in PlayerPrefs
/// </summary>
public class MixerSettings : MonoBehaviour
{
    public AudioMixer mixer;
    
    [Header("Настройки каналов")]
    public AudioChannelSettings[] channels;

    private const float MIN_VOLUME = 0.0001f;
    private const float MAX_VOLUME = 1f;
    private const string VolKeyPrefix = "Settings.Audio.Vol.";
    private const string MuteKeyPrefix = "Settings.Audio.Muted.";

    private readonly List<(Slider slider, UnityAction<float> action)> sliderListeners = new();
    private readonly List<(Toggle toggle, UnityAction<bool> action)> toggleListeners = new();

    private void Start()
    {
        InitializeChannels();
    }

    public static void ApplySavedBroAudioVolumes()
    {
        ApplySavedBroAudioChannel("Music", BroAudioType.Music);
        ApplySavedBroAudioChannel("Effects", BroAudioType.SFX | BroAudioType.Ambience);
        ApplySavedBroAudioChannel("UI", BroAudioType.UI);
    }

    private static void ApplySavedBroAudioChannel(string parameterName, BroAudioType targetType)
    {
        if (targetType == BroAudioType.None) return;

        string volKey = VolKeyPrefix + parameterName;
        string muteKey = MuteKeyPrefix + parameterName;
        if (!PlayerPrefs.HasKey(volKey) && !PlayerPrefs.HasKey(muteKey)) return;

        bool isMuted = PlayerPrefs.GetInt(muteKey, 0) == 1;
        float linear = Mathf.Clamp(PlayerPrefs.GetFloat(volKey, MAX_VOLUME), MIN_VOLUME, MAX_VOLUME);
        BroAudio.SetVolume(targetType, isMuted ? 0f : linear);
    }

    private static BroAudioType ResolveBroAudioType(AudioChannelSettings channel)
    {
        if (channel.broAudioType != BroAudioType.None)
        {
            return channel.broAudioType;
        }

        switch (channel.parameterName)
        {
            case "Music":
                return BroAudioType.Music;
            case "Effects":
                // Coin pickups currently sit in BroAudioType.Ambience, so Effects drives both until recategorized.
                return BroAudioType.SFX | BroAudioType.Ambience;
            case "UI":
                return BroAudioType.UI;
            default:
                return BroAudioType.None;
        }
    }

    private void InitializeChannels()
    {
        if (channels == null) return;

        foreach (var channel in channels)
        {
            if (channel == null || channel.volumeSlider == null || string.IsNullOrEmpty(channel.parameterName))
                continue;

            SetupSlider(channel);

            var channelCopy = channel;
            UnityAction<float> sliderAction = value => OnSliderChanged(value, channelCopy);
            channel.volumeSlider.onValueChanged.AddListener(sliderAction);
            sliderListeners.Add((channel.volumeSlider, sliderAction));

            if (channel.muteToggle != null)
            {
                UnityAction<bool> toggleAction = isOn => ToggleGroup(isOn, channelCopy);
                channel.muteToggle.onValueChanged.AddListener(toggleAction);
                toggleListeners.Add((channel.muteToggle, toggleAction));
            }
        }
    }

    private void SetupSlider(AudioChannelSettings channel)
    {
        channel.volumeSlider.minValue = MIN_VOLUME;
        channel.volumeSlider.maxValue = MAX_VOLUME;

        string volKey = VolKeyPrefix + channel.parameterName;
        string muteKey = MuteKeyPrefix + channel.parameterName;
        bool hasSaved = PlayerPrefs.HasKey(volKey) || PlayerPrefs.HasKey(muteKey);

        bool isMuted;
        float linear;

        if (hasSaved)
        {
            isMuted = PlayerPrefs.GetInt(muteKey, 0) == 1;
            linear = Mathf.Clamp(PlayerPrefs.GetFloat(volKey, MAX_VOLUME), MIN_VOLUME, MAX_VOLUME);
        }
        else if (mixer != null && mixer.GetFloat(channel.parameterName, out float currentValue))
        {
            isMuted = currentValue <= -79.9f;
            linear = isMuted ? MAX_VOLUME : Mathf.Clamp(Mathf.Pow(10f, currentValue / 20f), MIN_VOLUME, MAX_VOLUME);
        }
        else
        {
            isMuted = false;
            linear = MAX_VOLUME;
        }

        channel.savedVolume = linear;
        channel.volumeSlider.SetValueWithoutNotify(channel.savedVolume);
        if (channel.muteToggle != null)
        {
            channel.muteToggle.SetIsOnWithoutNotify(!isMuted);
        }

        ApplyChannelVolume(channel, isMuted ? 0f : linear, isMuted);
    }

    private void OnSliderChanged(float value, AudioChannelSettings channel)
    {
        channel.savedVolume = Mathf.Clamp(value, MIN_VOLUME, MAX_VOLUME);
        if (channel.muteToggle != null && !channel.muteToggle.isOn)
        {
            channel.muteToggle.SetIsOnWithoutNotify(true);
        }

        ApplyChannelVolume(channel, channel.savedVolume, isMuted: false);
        SaveChannelState(channel, isMuted: false);
    }

    public void SetGroupVolume(float volume, string parameterName)
    {
        if (mixer == null) return;
        float volumeDB = Mathf.Log10(Mathf.Max(volume, MIN_VOLUME)) * 20f;
        mixer.SetFloat(parameterName, volumeDB);
    }

    private void ApplyChannelVolume(AudioChannelSettings channel, float linearVolume, bool isMuted)
    {
        if (mixer != null && !string.IsNullOrEmpty(channel.parameterName))
        {
            float volumeDB = isMuted ? -80f : Mathf.Log10(Mathf.Max(linearVolume, MIN_VOLUME)) * 20f;
            mixer.SetFloat(channel.parameterName, volumeDB);
        }

        BroAudioType targetType = ResolveBroAudioType(channel);
        if (targetType != BroAudioType.None)
        {
            BroAudio.SetVolume(targetType, isMuted ? 0f : Mathf.Clamp01(linearVolume));
        }
    }

    private static void SaveChannelState(AudioChannelSettings channel, bool isMuted)
    {
        PlayerPrefs.SetFloat(VolKeyPrefix + channel.parameterName, Mathf.Clamp(channel.savedVolume, MIN_VOLUME, MAX_VOLUME));
        PlayerPrefs.SetInt(MuteKeyPrefix + channel.parameterName, isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ToggleGroup(bool isOn, AudioChannelSettings channel)
    {
        channel.savedVolume = Mathf.Clamp(channel.volumeSlider.value, MIN_VOLUME, MAX_VOLUME);
        bool isMuted = !isOn;
        ApplyChannelVolume(channel, isMuted ? 0f : channel.savedVolume, isMuted);
        SaveChannelState(channel, isMuted);
    }

    private void OnDestroy()
    {
        for (int i = 0; i < sliderListeners.Count; i++)
        {
            var (slider, action) = sliderListeners[i];
            if (slider != null) slider.onValueChanged.RemoveListener(action);
        }
        sliderListeners.Clear();

        for (int i = 0; i < toggleListeners.Count; i++)
        {
            var (toggle, action) = toggleListeners[i];
            if (toggle != null) toggle.onValueChanged.RemoveListener(action);
        }
        toggleListeners.Clear();
    }
}
