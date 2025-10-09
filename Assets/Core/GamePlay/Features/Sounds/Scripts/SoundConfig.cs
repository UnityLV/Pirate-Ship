using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu]
public class SoundConfig : SerializedScriptableObject
{
    [ShowInInspector]
    public AudioResource this[Sound sound] => sounds[sound];
    public SortedDictionary<Sound, AudioResource> sounds;
    
}