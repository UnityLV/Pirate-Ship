using System;
using Ami.BroAudio;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

public class OnClickSound : SoundBase ,IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Play();            
    }
}