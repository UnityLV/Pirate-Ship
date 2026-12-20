using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public float Horizontal { get { return (snapX) ? SnapFloat(input.x, AxisOptions.Horizontal) : input.x; } }
    public float Vertical { get { return (snapY) ? SnapFloat(input.y, AxisOptions.Vertical) : input.y; } }
    public Vector2 Direction { get { return new Vector2(Horizontal, Vertical); } }
    public float HandleRange { get { return handleRange + AdditionalHandleRange; } set { handleRange = Mathf.Abs(value); } }
    public float AdditionalHandleRange;
    public float DeadZone { get { return deadZone; } set { deadZone = Mathf.Abs(value); } }
    public AxisOptions AxisOptions { get { return axisOptions; } set { axisOptions = value; } }
    public bool SnapX { get { return snapX; } set { snapX = value; } }
    public bool SnapY { get { return snapY; } set { snapY = value; } }

    [SerializeField] private float handleRange = 1;
    [SerializeField] private float deadZone = 0;
    [SerializeField] private AxisOptions axisOptions = AxisOptions.Both;
    [SerializeField] private bool snapX = false;
    [SerializeField] private bool snapY = false;

    [Header("Phantom Input Settings")]
    [SerializeField] private bool allowPhantomInput = true;
    [SerializeField] private float edgeThreshold = 50f;
    [SerializeField] protected RectTransform background = null;
    [SerializeField] private RectTransform handle = null;
    private RectTransform baseRect = null;
    private Canvas canvas;
    private Camera cam;
    private Vector2 input = Vector2.zero;
    private bool isPhantomInputActive = false;
    private Vector2 phantomOriginScreen = Vector2.zero;
    private Vector2 phantomOriginInput = Vector2.zero;
    private int activePointerId = -1;
    public Vector3 Input => (Vector3)input;

    protected virtual void OnDisable()
    {
        activePointerId = -1;
        isPhantomInputActive = false;
        input = Vector2.zero;
        if (handle != null)
        {
            handle.anchoredPosition = Vector2.zero;
        }
    }

    protected virtual void Start()
    {
        DeadZone = deadZone;
        baseRect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            Debug.LogError("The Joystick is not placed inside a canvas");
        cam = canvas.worldCamera;
        Vector2 center = new Vector2(0.5f, 0.5f);
        background.pivot = center;
        handle.anchorMin = center;
        handle.anchorMax = center;
        handle.pivot = center;
        handle.anchoredPosition = Vector2.zero;
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != -1 && activePointerId != eventData.pointerId)
            return;
        activePointerId = eventData.pointerId;
        if (isPhantomInputActive)
            isPhantomInputActive = false;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (activePointerId != -1 && activePointerId != eventData.pointerId)
            return;

        if (isPhantomInputActive)
        {
            SetHandleScreenPosition(phantomOriginScreen);
            input = phantomOriginInput;
            return;
        }
        Vector2 position = RectTransformUtility.WorldToScreenPoint(cam, background.position);
        Vector2 radius = background.sizeDelta / 2;
        input = (eventData.position - position) / (radius * canvas.scaleFactor);
        FormatInput();
        HandleInput(input.magnitude, input.normalized, radius, cam);
        SetHandleScreenPosition(eventData.position);
    }

    private void SetHandleScreenPosition(Vector2 screenPos)
    {
        if (handle == null) return;
        if (cam == null)
        {
            handle.position = new Vector3(screenPos.x, screenPos.y, handle.position.z);
        }
        else
        {
            float z = handle.position.z;
            Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Mathf.Abs(z - cam.transform.position.z)));
            handle.position = new Vector3(worldPos.x, worldPos.y, z);
        }
    }

    protected virtual void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
    {
        if (magnitude > deadZone)
        {
            if (magnitude > 1)
                input = normalised;
        }
        else
            input = Vector2.zero;
    }

    private void FormatInput()
    {
        if (axisOptions == AxisOptions.Horizontal)
            input = new Vector2(input.x, 0f);
        else if (axisOptions == AxisOptions.Vertical)
            input = new Vector2(0f, input.y);
    }

    private float SnapFloat(float value, AxisOptions snapAxis)
    {
        if (value == 0) return value;
        if (axisOptions == AxisOptions.Both)
        {
            float angle = Vector2.Angle(input, Vector2.up);
            if (snapAxis == AxisOptions.Horizontal)
            {
                if (angle < 22.5f || angle > 157.5f) return 0;
                else return (value > 0) ? 1 : -1;
            }
            else if (snapAxis == AxisOptions.Vertical)
            {
                if (angle > 67.5f && angle < 112.5f) return 0;
                else return (value > 0) ? 1 : -1;
            }
            return value;
        }
        else
        {
            if (value > 0) return 1;
            if (value < 0) return -1;
        }
        return 0;
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        if (activePointerId != -1 && activePointerId != eventData.pointerId)
            return;
        activePointerId = -1;

        if (allowPhantomInput)
        {
            Vector2 pos = eventData.position;
            bool isNearEdge = pos.x <= edgeThreshold || pos.x >= Screen.width - edgeThreshold ||
                              pos.y <= edgeThreshold || pos.y >= Screen.height - edgeThreshold;
            if (isNearEdge && input.magnitude > deadZone)
            {
                isPhantomInputActive = true;
                phantomOriginScreen = eventData.position;
                phantomOriginInput = input;
                return;
            }
        }
        isPhantomInputActive = false;
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    protected Vector2 ScreenPointToAnchoredPosition(Vector2 screenPosition)
    {
        Vector2 localPoint = Vector2.zero;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, screenPosition, cam, out localPoint))
        {
            Vector2 pivotOffset = baseRect.pivot * baseRect.sizeDelta;
            return localPoint - (background.anchorMax * baseRect.sizeDelta) + pivotOffset;
        }
        return Vector2.zero;
    }
}

public enum AxisOptions { Both, Horizontal, Vertical }
