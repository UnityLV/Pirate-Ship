using Core.GamePlay.Features.Tools.Scripts;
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

        screenFade.Enable();
        guideScreen.Enable();
        inGameMenu.Disable();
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
    
    /// <summary>
    /// Проверяет, был ли выполнен тап/клик (завершение касания или отпускание кнопки мыши).
    /// Работает как на мобильных устройствах, так и на ПК.
    /// </summary>
    /// <returns>True, если произошел тап или клик.</returns>
    public static bool IsTapOrClick()
    {
        // Проверка тача на мобильных устройствах
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
        {
            return true;
        }
    
        // Проверка клика мыши на ПК
        if (Input.GetMouseButtonUp(0))
        {
            return true;
        }
    
        return false;
    }
}