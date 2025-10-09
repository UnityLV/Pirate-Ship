using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System;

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

    private void Start()
    {
        InitializeChannels();
    }

    private void InitializeChannels()
    {
        foreach (var channel in channels)
        {
            if (channel.volumeSlider == null || string.IsNullOrEmpty(channel.parameterName))
                continue;

            // Настраиваем слайдер
            SetupSlider(channel);
            
            // Подписываемся на события слайдера
            var channelCopy = channel; // Захватываем переменную для замыкания
            channel.volumeSlider.onValueChanged.AddListener(value => 
                SetGroupVolume(value, channelCopy.parameterName));

            // Подписываемся на события тоггла, если он есть
            if (channel.muteToggle != null)
            {
                channel.muteToggle.onValueChanged.AddListener(isOn => 
                    ToggleGroup(isOn, channelCopy));
            }
        }
    }

    private void SetupSlider(AudioChannelSettings channel)
    {
        channel.volumeSlider.minValue = MIN_VOLUME;
        channel.volumeSlider.maxValue = MAX_VOLUME;
        
        // Устанавливаем начальное значение из миксера
        if (mixer.GetFloat(channel.parameterName, out float currentValue))
        {
            channel.savedVolume = Mathf.Pow(10f, currentValue / 20f);
            channel.volumeSlider.value = channel.savedVolume;
        }
        else
        {
            channel.savedVolume = MAX_VOLUME;
            channel.volumeSlider.value = MAX_VOLUME;
        }
    }

    public void SetGroupVolume(float volume, string parameterName)
    {
        // Конвертируем линейное значение (0.0001-1) в децибелы (-80 до 0)
        float volumeDB = Mathf.Log10(Mathf.Max(volume, MIN_VOLUME)) * 20f;
        mixer.SetFloat(parameterName, volumeDB);
    }

    private void ToggleGroup(bool isOn, AudioChannelSettings channel)
    {
        if (isOn)
        {
            // Включаем - восстанавливаем сохранённое значение
            channel.savedVolume = channel.volumeSlider.value;
            SetGroupVolume(channel.savedVolume, channel.parameterName);
        }
        else
        {
            // Выключаем - сохраняем текущее значение и отключаем звук
            channel.savedVolume = channel.volumeSlider.value;
            mixer.SetFloat(channel.parameterName, -80f);
        }
    }

    private void OnDestroy()
    {
        // Отписываемся от всех событий
        foreach (var channel in channels)
        {
            channel.volumeSlider?.onValueChanged.RemoveAllListeners();
            channel.muteToggle?.onValueChanged.RemoveAllListeners();
        }
    }
}
