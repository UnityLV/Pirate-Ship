using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// places stage marker icons along the vertical boss hp bar
/// </summary>
public class BossStatesSliderMarks : MonoBehaviour
{
    public Image[] marks;

    public void TryEnableMarks(Boss boss)
    {
        BossStages bossStages = boss.GetComponentInChildren<BossStages>();
        if (bossStages == null)
        {
            this.Disable();
            return;
        }
        this.Enable();
        float size = marks[0].transform.parent.GetComponent<RectTransform>().rect.height;
        for (int i = 0; i < bossStages.healthLeftPercentStages.Length; i++)
        {
            float normalizePos = bossStages.healthLeftPercentStages[i];
            marks[i].transform.localPosition = new Vector3(0, (size * normalizePos) - (size * 0.5f), 0);
            marks[i].Enable();
        }

        for (int i = bossStages.healthLeftPercentStages.Length; i < marks.Length; i++)
        {
            marks[i].Disable();
        }
    }
}