using UnityEngine;
using UnityEngine.EventSystems;

public class SteeringWheelUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Bus")]
    [SerializeField] private BusController3D busController;

    [Header("Steering Settings")]
    [SerializeField] private float maxRotation = 120f;
    [SerializeField] private float steeringSensitivity = 1f;
    [SerializeField] private float returnSpeed = 180f;

    private RectTransform wheel;
    private float currentRotation;
    private bool dragging;

    private void Awake()
    {
        wheel = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (!dragging)
        {
            currentRotation = Mathf.MoveTowards(
                currentRotation,
                0f,
                returnSpeed * Time.deltaTime
            );

            ApplyWheelRotation();
            SendSteering();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        dragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging)
            return;

        Vector2 delta = eventData.delta;

        // Horizontal finger movement controls the wheel.
        float rotationAmount = -delta.x * steeringSensitivity;

        currentRotation += rotationAmount;

        currentRotation = Mathf.Clamp(
            currentRotation,
            -maxRotation,
            maxRotation
        );

        ApplyWheelRotation();
        SendSteering();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
    }

    private void ApplyWheelRotation()
    {
        // Rotate ONLY around the wheel's own Z axis.
        wheel.localRotation = Quaternion.Euler(
            0f,
            0f,
            currentRotation
        );
    }

    private void SendSteering()
    {
        if (busController == null)
            return;

        float steeringValue = currentRotation / maxRotation;

        busController.SetSteeringInput(-steeringValue);
    }
}