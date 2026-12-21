using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// pauses on first run to show the guide screen; Showed stays true for the rest of the session
/// </summary>
internal class EnterGameGuideState : StateBase<string>
{
    public static bool Showed = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Showed = false;
    }

    public EnterGameGuideState() : base(false,true)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("EnterGameGuideState OnEnter");

        if (screenFade != null) screenFade.Enable();
        if (guideScreen != null) guideScreen.Enable();
        if (inGameMenu != null) inGameMenu.Disable();
        Time.timeScale = 0;
    }

    public override void OnExit()
    {
        Debug.Log("EnterGameGuideState OnExit");

        if (screenFade != null)
        {
            screenFade.Disable();
        }
        if (guideScreen != null)
        {
            guideScreen.Disable();
        }
        
        Showed = true;
        Event.ExitedGuide?.Invoke();
    }
    
}