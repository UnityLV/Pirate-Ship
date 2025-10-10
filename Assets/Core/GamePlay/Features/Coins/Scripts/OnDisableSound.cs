using Ami.BroAudio;
using UnityEngine;

public class OnDisableSound : MonoBehaviour
{
    [SerializeField] private SoundID _sound;
    public bool _asBGM = false;
 

   private void OnDisable()
    {
        if (_asBGM)
        {
            BroAudio.Play(_sound).AsBGM();
        }
        else
        {
            BroAudio.Play(_sound, transform.position);
        }
    }
}