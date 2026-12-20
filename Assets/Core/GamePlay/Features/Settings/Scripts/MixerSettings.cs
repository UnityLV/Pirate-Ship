using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[Serializable]
public class AudioChannelSettings
{
    [Tooltip("Имя exposed параметра в AudioMixer (например: MusicVolume)")]
    public string parameterName;
    
    [Tooltip("Слайдер для управления громкостью")]
    public Slider volumeSlider;
    
    [Tooltip("Тоггл для включения/выключения канала")]
    public Toggle muteToggle;
    
    [HideInInspector]
    public float savedVolume = 1f;
}

public class MixerSettings : MonoBehaviour
{
    public AudioMixer mixer;
    
    [Header("Настройки каналов")]
    public AudioChannelSettings[] channels;

    private const float MIN_VOLUME = 0.0001f;
    private const float MAX_VOLUME = 1f;

    private readonly List<(Slider slider, UnityAction<float> action)> sliderListeners = new();
    private readonly List<(Toggle toggle, UnityAction<bool> action)> toggleListeners = new();

    private void Start()
    {
        InitializeChannels();
    }

    private void InitializeChannels()
    {
        if (mixer == null || channels == null) return;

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

        if (mixer.GetFloat(channel.parameterName, out float currentValue))
        {
            bool isMuted = currentValue <= -79.9f;
            float linear = Mathf.Clamp(Mathf.Pow(10f, currentValue / 20f), MIN_VOLUME, MAX_VOLUME);
            channel.savedVolume = isMuted ? MAX_VOLUME : linear;
            channel.volumeSlider.SetValueWithoutNotify(channel.savedVolume);
            if (channel.muteToggle != null)
            {
                channel.muteToggle.SetIsOnWithoutNotify(!isMuted);
            }
        }
        else
        {
            channel.savedVolume = MAX_VOLUME;
            channel.volumeSlider.SetValueWithoutNotify(MAX_VOLUME);
            if (channel.muteToggle != null)
            {
                channel.muteToggle.SetIsOnWithoutNotify(true);
            }
        }
    }

    private void OnSliderChanged(float value, AudioChannelSettings channel)
    {
        channel.savedVolume = value;
        if (channel.muteToggle != null && !channel.muteToggle.isOn)
        {
            channel.muteToggle.SetIsOnWithoutNotify(true);
        }
        SetGroupVolume(value, channel.parameterName);
    }

    public void SetGroupVolume(float volume, string parameterName)
    {
        if (mixer == null) return;
        float volumeDB = Mathf.Log10(Mathf.Max(volume, MIN_VOLUME)) * 20f;
        mixer.SetFloat(parameterName, volumeDB);
    }

    private void ToggleGroup(bool isOn, AudioChannelSettings channel)
    {
        if (isOn)
        {
            channel.savedVolume = channel.volumeSlider.value;
            SetGroupVolume(channel.savedVolume, channel.parameterName);
        }
        else
        {
            channel.savedVolume = channel.volumeSlider.value;
            mixer.SetFloat(channel.parameterName, -80f);
        }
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
