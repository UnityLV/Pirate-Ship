using System;
using Ami.BroAudio;
using Ami.BroAudio.Runtime;
using UnityEngine;


public class GameInit : MonoBehaviour
{
    private void Start()
    {
        SoundManager.Init();
        Application.targetFrameRate = 60;
       
    }
}