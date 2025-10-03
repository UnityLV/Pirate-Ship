using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementView : MonoBehaviour
{
    public TMP_Text id;
    public TMP_Text title;
    public TMP_Text description;
    public TMP_Text progress;
    public Slider ProgressSlider;

    public Image locked;
    public Image unlocked;
    
    public void Set(AchievementDefinition data)
    {
        id.text = data.Id;
        title.text = data.Title;
        description.text = data.Description;
        AchievementState state = data.State;
        
        locked.gameObject.SetActive(state.unlocked == false);
        unlocked.gameObject.SetActive(state.unlocked);

        if (data.IsIncremental)
        {
            ProgressSlider.gameObject.SetActive(true);
            ProgressSlider.value = data.GetProgressNormalized;
        }
        else
        {
            ProgressSlider.gameObject.SetActive(false);
        }
 
    }
}