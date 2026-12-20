using Ami.BroAudio;
using UnityEngine;

public class OnDisableSound : MonoBehaviour
{
    [SerializeField] private SoundID _sound;
    public bool _asBGM = false;
    private static bool _isQuitting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitQuitHandler()
    {
        _isQuitting = false;
        Application.quitting -= OnQuitting;
        Application.quitting += OnQuitting;
    }

    private static void OnQuitting() => _isQuitting = true;

    private void OnDisable()
    {
        if (_isQuitting || !gameObject.scene.isLoaded)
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