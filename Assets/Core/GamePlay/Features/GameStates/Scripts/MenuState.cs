using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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

        moveSystem.SetActive(false);
        moneyText.DisableParent();
        playerHealthUi.Disable();
        menuButton.GetComponentInChildren<TMP_Text>().text = "Back to Game";
        settingsButton.Enable();
        playerFocus.Focus(true);
        player.GetComponentInChildren<WorldDragElementProvider>()?.EnableDrag();
        inputTypeButton.Disable();
        EventSystem.current?.SetSelectedGameObject(null);
        Event.EnteringMenu?.Invoke();
    }


    /// <summary>
    /// Timescale 1 will be set in next state after exit count down is finished
    /// </summary>
    public override void OnExit()
    {
        Debug.Log("MenuState OnExit");

        inGameMenu.Disable();

        moveSystem.SetActive(true);
        moneyText.EnableParent();
        playerHealthUi.Enable();
        menuButton.GetComponentInChildren<TMP_Text>().text = "Menu";
        settingsButton.Disable();
        settings.Disable();
        playerFocus.Focus(false);
        player.GetComponentInChildren<WorldDragElementProvider>()?.DisableDrag();
        inputTypeButton.Enable();
        EventSystem.current?.SetSelectedGameObject(null);

        Event.ExitingMenu?.Invoke();
    }
}


public class SettingsState : StateBase<string>
{
    public SettingsState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("SettingsState OnEnter");
    }

    /// <summary>
    /// Timescale 1 will be set in next state after exit count down is finished
    /// </summary>
    public override void OnExit()
    {
        Debug.Log("SettingsState OnExit");
    }
}