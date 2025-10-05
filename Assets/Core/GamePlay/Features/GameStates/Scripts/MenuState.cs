using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityHFSM;

public class MenuState : StateBase<string>
{

    public MenuState() : base(false)
    {
        
    }

    public override void OnEnter()
    {
        Debug.Log("MenuState OnEnter");
        Time.timeScale = 0;
        
        inGameMenu.Enable();
        
        joystickRect.Disable();
        moneyText.transform.parent.Disable();
        playerHealthUi.Disable();
        
    }

    /// <summary>
    /// Timescale 1 will be set in next state after exit count down is finished
    /// </summary>
    public override void OnExit()
    {
        Debug.Log("MenuState OnExit");

        inGameMenu.Disable();
        
        joystickRect.Enable();
        moneyText.transform.parent.Enable();
        playerHealthUi.Enable();
 
    }
}