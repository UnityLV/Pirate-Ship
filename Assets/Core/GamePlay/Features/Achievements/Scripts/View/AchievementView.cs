using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// displays a single achievement definition and its locked/unlocked progress state
/// </summary>
public class AchievementView : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text description;
    public Slider ProgressSlider;

    public Image locked;
    public Image unlocked;
    
    public void Set(AchievementDefinition data)
    {
        gameObject.name = data.Id;
        title.text = data.Title;
        description.text = data.Description;
        AchievementState state = data.State;
        
        locked.gameObject.SetActive(state.unlocked == false);
        unlocked.gameObject.SetActive(state.unlocked);

        if (data.IsIncremental)
        {
            ProgressSlider.Enable();
            ProgressSlider.value = data.GetProgressNormalized;
        }
        else
        {
            ProgressSlider.Disable();
        }
 
    }
}