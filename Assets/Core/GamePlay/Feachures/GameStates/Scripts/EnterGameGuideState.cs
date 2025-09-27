using UnityEngine;
using UnityHFSM;

internal class EnterGameGuideState : StateBase<string>
{
    public EnterGameGuideState() : base(false)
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

        fadeScreen.gameObject.SetActive(false);
        guideScreen.gameObject.SetActive(false);
    }
}