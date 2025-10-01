using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;
    public float ExtraSpeed = 0;//from upgrade
    [HideInInspector] public float AdditionalHoldSpeed;

    private float FinalSpeed => Speed + AdditionalHoldSpeed + ExtraSpeed;


    private void Update()
    {
        return;
        if (input == null || player == null)
        {
            return;
        }

        Vector3 direction = input.Direction;

        float magnitude = direction.magnitude; 
        magnitude = speedCurve.Evaluate(magnitude);
        player.transform.Translate(direction.normalized * Time.deltaTime * FinalSpeed * magnitude);
    }
    
    Vector3 direction = Vector3.zero;
    private void FixedUpdate()
    {
        //return;
        if (input == null || player == null)
        {
            //return;
        }

        if (input.Direction == Vector2.zero)
        {
            direction = Vector3.Lerp(direction, input.Direction, Time.deltaTime * 5);
        }
        else
        {
            direction = input.Direction;
        }

        float magnitude = speedCurve.Evaluate(direction.magnitude);
    
    
        playerRB.linearVelocity = direction.normalized * (FinalSpeed * magnitude);
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        // ??????? ????? ????? GUI.
        GUIStyle style = new GUIStyle();

        // ?????? ?????? ??????.
        style.fontSize = 74; // ?? ?????? ??????? ????? ?????? ??????.

        // ?????? ???? ??????.
        style.normal.textColor = Color.white; // ?? ???????, ????? ?????????? ?????? ????.

        // ??????? ?????, ????????? ????????? ?????.
        GUI.Label(new Rect(40, 240, 200, 40), "Speed: " + FinalSpeed.ToString("F1"), style);
    }
#endif
}