using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public float Speed = 6;
    [HideInInspector] public float AdditionalHoldSpeed;

    private float FinalSpeed => Speed + AdditionalHoldSpeed;
    private void Awake()
    {
        playerMovement = this;
    }

    private void Update()
    {
        return;
        if (joystick == null || player == null)
        {
            return;
        }

        Vector3 direction = joystick.Input;

        float magnitude = direction.magnitude; 
        magnitude = speedCurve.Evaluate(magnitude);
        player.transform.Translate(direction.normalized * Time.deltaTime * FinalSpeed * magnitude);
    }
    
    Vector3 direction = Vector3.zero;
    private void FixedUpdate()
    {
        //return;
        if (joystick == null || player == null)
        {
            return;
        }

        if (joystick.Input == Vector3.zero)
        {
            direction = Vector3.Lerp(direction, joystick.Input, Time.deltaTime * 5);
        }
        else
        {
            direction = joystick.Input;
        }
    
        
        Debug.unityLogger.Log(direction);
        float magnitude = speedCurve.Evaluate(direction.magnitude);
    
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
    
        rb.linearVelocity = direction.normalized * (FinalSpeed * magnitude);
    }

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
}