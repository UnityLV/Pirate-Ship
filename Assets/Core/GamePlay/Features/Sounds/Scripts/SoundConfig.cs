using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu]
public class SoundConfig : SerializedScriptableObject
{
    public SortedDictionary<Sound, AudioSettings[]> sounds;

    private void OnValidate()
    {
        sounds = new();
        foreach (Sound sound in Enum.GetValues(typeof(Sound)))
        {
            sounds[sound] = new AudioSettings[1];
        }
    }

    [Serializable]
    public class AudioSettings
    {
        public AudioClip clip;
        public float startTime;
        public float duration;
        public float volume;
    }
}