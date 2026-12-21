using Ami.BroAudio;
using UnityEngine;

public class OnDisableSound : MonoBehaviour
{
    [SerializeField] private SoundID _sound;
    public bool _asBGM = false;

    private void OnDisable()
    {
        if (!this.IsAliveInGameplay())
        {
            return;
        }

        if (_asBGM)
        {
            BroAudio.Play(_sound).AsBGM().SetTransition(Transition.CrossFade, 0.1f);
        }
        else
        {
            BroAudio.Play(_sound, transform.position);
        }
    }
}