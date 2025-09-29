using Unity.VisualScripting;
using UnityEngine;
using UnityHFSM;

public class BossBattleState : StateBase<string>
{
    public BossBattleState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("BossBattleState OnEnter");
        //
        Boss boss = Boss.Current;
        
        foreach (var component in boss.GetComponents<MonoBehaviour>())
        {
            component.enabled = true;
        }

        if (boss.TryGetComponent(out Health health))
        {
            health.healthSlider = bossHelathSlider;
            
            bossHelathSlider.value = bossHelathSlider.maxValue;
            bossHelathSlider.gameObject.SetActive(true);
        }
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("BossBattleState OnExit");
        bossTimer.Reset();
        bossHelathSlider.gameObject.SetActive(false);
    }
}