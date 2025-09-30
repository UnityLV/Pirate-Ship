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
        
        inGameMenu.gameObject.SetActive(true);
        
        joystickRect.gameObject.SetActive(false);
        moneyText.transform.parent.gameObject.SetActive(false);
        playerHealthUi.gameObject.SetActive(false);
        
    }

    /// <summary>
    /// Timescale 1 will be set in next state after exit count down is finished
    /// </summary>
    public override void OnExit()
    {
        Debug.Log("MenuState OnExit");

        inGameMenu.gameObject.SetActive(false);
        
        joystickRect.gameObject.SetActive(true);
        moneyText.transform.parent.gameObject.SetActive(true);
        playerHealthUi.gameObject.SetActive(true);
 
    }
}