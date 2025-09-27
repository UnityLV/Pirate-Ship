using Sirenix.Serialization;
using UnityEngine;
using UnityHFSM;

public class MenuState : StateBase<string>
{

    public MenuState() : base(false)
    {
        
    }

    public override void OnEnter()
    {
        Debug.Log("GameplayMenuState OnEnter");
        joystickRect.gameObject.SetActive(false);
        inGameMenu.gameObject.SetActive(true);
        Time.timeScale = 0;
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("GameplayMenuState OnExit");

        inGameMenu.gameObject.SetActive(false);
    }
}