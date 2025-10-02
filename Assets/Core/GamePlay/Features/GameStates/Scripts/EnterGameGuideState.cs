using UnityEngine;
using UnityHFSM;

internal class EnterGameGuideState : StateBase<string>
{
    public static bool Showed = false;
    public EnterGameGuideState() : base(false,true)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("EnterGameGuideState OnEnter");

        fadeScreen.gameObject.SetActive(true);
        guideScreen.gameObject.SetActive(true);
        inGameMenu.gameObject.SetActive(false);
        Time.timeScale = 0;
       
    }

    public override void OnExit()
    {
        Debug.Log("EnterGameGuideState OnExit");

        if (fadeScreen != null)
        {
            fadeScreen.gameObject.SetActive(false);
        }
        if (guideScreen != null)
        {
            guideScreen.gameObject.SetActive(false);
        }
        
        Showed = true;
    }
}