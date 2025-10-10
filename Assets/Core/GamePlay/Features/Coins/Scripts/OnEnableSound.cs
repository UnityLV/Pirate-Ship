using Ami.BroAudio;
using UnityEngine;

public class OnEnableSound : MonoBehaviour
{
    [SerializeField] private SoundID _sound;
    public PlaybackGroup overrideGroup = null;
    public bool asBGM = false;
    private void OnEnable()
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
}