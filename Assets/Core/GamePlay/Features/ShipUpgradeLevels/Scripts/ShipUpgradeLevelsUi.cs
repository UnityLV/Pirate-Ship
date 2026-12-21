using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// displays current ship level slider, upgrade cost and max-level button state
/// </summary>
public class ShipUpgradeLevelsUi : MonoBehaviour
{
    public TMP_Text titleText;
    public Slider shipLevelsSlider;
    public TMP_Text levelText;
    public Button upgradeButton;


    private void OnEnable()
    {
        Event.ShipUpgraded += Display;
        upgradeButton.onClick.AddListener(OnUpgradeClick);
        Display();
    }

    private void OnDisable()
    {
        Event.ShipUpgraded -= Display;
        upgradeButton.onClick.RemoveListener(OnUpgradeClick);
    }

    public void Display()
    {
        DisplayShipLevel();

        if (IsShipMaxLevel())
        {
            titleText.enabled = false;
            ShowMaxLevelOnUpgradeButton();
        }
        else
        {
            titleText.enabled = true;
            SetupUpgradeButton();
        }
    }


    private void SetupUpgradeButton()
    {
        upgradeButton.interactable = true;
        upgradeButton.GetComponentInChildren<TMP_Text>().text = $"Upgrade\n{GetShipUpgradeCost()}$";
    }

    private void OnUpgradeClick()
    {
        Event.ShipUpgradeAsk?.Invoke();
    }

    private void ShowMaxLevelOnUpgradeButton()
    {
        upgradeButton.interactable = false;
        upgradeButton.GetComponentInChildren<TMP_Text>().text = "Max Level";
    }

    private bool IsShipMaxLevel()
    {
        return userData.ShipLevel >= UserData.ShipMaxLevel;
    }

    private void DisplayShipLevel()
    {
        shipLevelsSlider.value = userData.ShipLevel;
        levelText.text = $"Level {userData.ShipLevel}";
    }
}