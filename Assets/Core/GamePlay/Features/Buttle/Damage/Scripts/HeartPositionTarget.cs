using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ZLinq;

/// <summary>
/// finds target ui heart slot for flying heal pickups
/// </summary>
[DefaultExecutionOrder(1)] //affter health set
public class HeartPositionTarget : MonoBehaviour
{
    //count heart that in animation state as players,
    //to do not consume more health that user can have at the end of atimation
    public bool CanUsefullyHeal()
    {
        return (MovingInUiHeart.active.Count + playerHelath.CurrentHealth) < playerHelath.maxHealth;
    }

    public Vector3 GetEmptyHeartPosition()
    {
        var emptySprite = playerHealthUi.healths.AsValueEnumerable()
            .FirstOrDefault(h => h.sprite == playerHealthUi.noHelathSprite);

        if (emptySprite != null)
        {
            Transform t = emptySprite.transform;
            return t.transform.localPosition + t.transform.parent.localPosition;
        }

        //if add health to already full healths
        return playerHealthUi.healths[^1].transform.parent.localPosition;
    }
}