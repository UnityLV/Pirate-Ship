using UnityEngine;

/// <summary>
/// holds player speed config and combines base, upgrade and hold-boost speeds into FinalSpeed
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;
    public float ExtraSpeed = 0;//from upgrade
    [HideInInspector] public float AdditionalHoldSpeed;
    public float FinalSpeed => Speed + AdditionalHoldSpeed + ExtraSpeed;
    
}