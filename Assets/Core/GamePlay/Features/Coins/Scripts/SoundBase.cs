using Ami.BroAudio;
using UnityEngine;

public class SoundBase : MonoBehaviour
{
    [SerializeField] private SoundID _sound;
    public PlaybackGroup overrideGroup = null;
    public bool asBGM = false;

    public void Play()
    {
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
        if (asBGM)
        {
            BroAudio.Play(_sound, overrideGroup).AsBGM();
        }
        else
        {
            BroAudio.Play(_sound, Camera.main.ScreenToWorldPoint(position), overrideGroup);
        }
    }
}