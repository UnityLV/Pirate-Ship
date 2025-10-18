using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;
    public float ExtraSpeed = 0;//from upgrade
    [HideInInspector] public float AdditionalHoldSpeed;
    public float FinalSpeed => Speed + AdditionalHoldSpeed + ExtraSpeed;
    
}