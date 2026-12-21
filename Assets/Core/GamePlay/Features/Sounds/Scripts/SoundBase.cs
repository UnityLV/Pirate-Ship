using Ami.BroAudio;
using UnityEngine;

/// <summary>
/// base component wrapping BroAudio play helpers (world, explicit, or screen-to-world position)
/// </summary>
public class SoundBase : MonoBehaviour
{
    [SerializeField] private SoundID _sound;
    public PlaybackGroup overrideGroup = null;
    public bool asBGM = false;

    public void Play()
    {
        if (!_sound.IsValid()) return;
        if (asBGM)
        {
            BroAudio.Play(_sound, overrideGroup).AsBGM();
        }
        else
        {
            BroAudio.Play(_sound, transform.position, overrideGroup);
        }
    }

    public void Play(Vector2 position)
    {
        if (!_sound.IsValid()) return;
        if (asBGM)
        {
            BroAudio.Play(_sound, overrideGroup).AsBGM();
        }
        else
        {
            BroAudio.Play(_sound, position, overrideGroup);
        }
    }

    public void PlayOnScreenPosition(Vector2 position)
    {
        if (!_sound.IsValid()) return;
        if (asBGM)
        {
            BroAudio.Play(_sound, overrideGroup).AsBGM();
        }
        else
        {
            Camera cam = Camera.main;
            Vector3 worldPos = cam != null ? cam.ScreenToWorldPoint(position) : transform.position;
            BroAudio.Play(_sound, worldPos, overrideGroup);
        }
    }
}