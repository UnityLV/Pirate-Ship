using Core.GamePlay.Features.Tools.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class BossStatesSliderMarks : MonoBehaviour
{
    public Image[] marks;

    public void TryEnableMarks(Boss boss)
    {
        Stages stages = boss.GetComponentInChildren<Stages>();
        if (stages == null)
        {
            this.Disable();
            return;
        }
        this.Enable();
        float size = marks[0].transform.parent.GetComponent<RectTransform>().rect.height;
        for (int i = 0; i < stages.healthLeftPercentStages.Length; i++)
        {
            float normalizePos = stages.healthLeftPercentStages[i];
            marks[i].transform.localPosition = new Vector3(0, (size * normalizePos) - (size * 0.5f), 0);
            marks[i].Enable();
        }

        for (int i = stages.healthLeftPercentStages.Length; i < marks.Length; i++)
        {
            marks[i].Disable();
        }
    }
}