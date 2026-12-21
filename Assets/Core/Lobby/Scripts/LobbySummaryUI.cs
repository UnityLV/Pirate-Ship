using TMPro;
using UnityEngine;

/// <summary>
/// Displays saved lifetime stats on the Lobby screen and exposes a clean Quit action.
/// </summary>
public class LobbySummaryUI : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text startingGoldText;
    [SerializeField] private TMP_Text bestLoopText;
    [SerializeField] private TMP_Text bossesDefeatedText;
    [SerializeField] private PopUp confirmErasePopUp;

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        UserData.LoadProgress();

        if (highScoreText != null)
        {
            highScoreText.text = $"Best: ${UserData.hightScore:N0}";
        }

        if (startingGoldText != null)
        {
            startingGoldText.text = $"Start Gold: ${UserData.startingGold:N0}";
        }

        if (bestLoopText != null)
        {
            bestLoopText.text = $"Best Loop: {UserData.bestLoop}";
        }

        if (bossesDefeatedText != null)
        {
            bossesDefeatedText.text = $"Bosses: {UserData.bossesDefeatedTotal}";
        }
    }

    public void EraseAllProgress()
    {
        if (confirmErasePopUp != null)
        {
            confirmErasePopUp.Show(new PopUp.PopUpRequestData(
                "Reset all progress, starting gold and medals?",
                "Erase All",
                "Erase",
                "Cancel",
                PerformEraseAll));
            return;
        }

        PerformEraseAll();
    }

    private void PerformEraseAll()
    {
        GameProgressStorage.ResetProgress();
        if (AchievementManager.This != null)
        {
            AchievementManager.This.ResetAll();
        }
        Refresh();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
