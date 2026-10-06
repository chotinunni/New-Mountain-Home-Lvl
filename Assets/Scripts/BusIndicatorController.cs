using UnityEngine;

public class BusIndicatorController : MonoBehaviour
{
    [Header("Steering Wheels")]
    [SerializeField] private WheelCollider leftSteeringWheel;
    [SerializeField] private WheelCollider rightSteeringWheel;

    [Header("Exterior Left Indicators")]
    [SerializeField] private GameObject[] leftIndicators;

    [Header("Exterior Right Indicators")]
    [SerializeField] private GameObject[] rightIndicators;

    [Header("Hazard UI Button")]
    [SerializeField] private GameObject hazardButton;

    [Header("UI Turn Indicators")]
    [SerializeField] private GameObject uiLeftIndicator;
    [SerializeField] private GameObject uiRightIndicator;

    [Header("Automatic Steering Indicator")]
    [SerializeField] private float indicatorAngle = 10f;

    [Header("Blink Settings")]
    [SerializeField] private float blinkInterval = 0.5f;

    private bool leftTurn;
    private bool rightTurn;

    private bool hazardOn;

    private float blinkTimer;
    private bool blinkState;

    private void Update()
    {
        UpdateAutomaticIndicators();
        UpdateHazardBlink();
        // Keyboard shortcut: I
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleHazard();
        }
    }

    // =========================================================
    // AUTOMATIC STEERING INDICATORS
    // =========================================================

    private void UpdateAutomaticIndicators()
    {
        if (leftSteeringWheel == null || rightSteeringWheel == null)
            return;

        float leftAngle = leftSteeringWheel.steerAngle;
        float rightAngle = rightSteeringWheel.steerAngle;

        // LEFT
        if (leftAngle < -indicatorAngle)
        {
            leftTurn = true;
            rightTurn = false;
        }
        // RIGHT
        else if (rightAngle > indicatorAngle)
        {
            leftTurn = false;
            rightTurn = true;
        }
        // CENTER
        else if (Mathf.Abs(leftAngle) < indicatorAngle &&
                 Mathf.Abs(rightAngle) < indicatorAngle)
        {
            leftTurn = false;
            rightTurn = false;
        }

        // Automatic indicators are NOT affected by hazard UI.
        if (!hazardOn)
        {
            SetIndicatorGroup(leftIndicators, leftTurn);
            SetIndicatorGroup(rightIndicators, rightTurn);

            // UI indicators
            SetUIIndicator(uiLeftIndicator, leftTurn);
            SetUIIndicator(uiRightIndicator, rightTurn);
        }
    }

    // =========================================================
    // HAZARD BUTTON
    // =========================================================

    public void ToggleHazard()
    {
        hazardOn = !hazardOn;

        Debug.Log("Hazard: " + (hazardOn ? "ON" : "OFF"));

        if (hazardOn)
        {
            blinkTimer = 0f;
            blinkState = true;

            // Immediately turn both indicators ON
            SetIndicatorGroup(leftIndicators, true);
            SetIndicatorGroup(rightIndicators, true);

            SetUIIndicator(uiLeftIndicator, true);
            SetUIIndicator(uiRightIndicator, true);
        }
        else
        {
            blinkTimer = 0f;
            blinkState = false;

            // Turn off hazard indicators
            SetIndicatorGroup(leftIndicators, false);
            SetIndicatorGroup(rightIndicators, false);

            SetUIIndicator(uiLeftIndicator, false);
            SetUIIndicator(uiRightIndicator, false);
        }

        // IMPORTANT:
        // We NEVER disable hazardButton here.
        // The button stays visible and usable.
    }

    // =========================================================
    // HAZARD BLINKING
    // =========================================================

    private void UpdateHazardBlink()
    {
        if (!hazardOn)
            return;

        blinkTimer += Time.deltaTime;

        if (blinkTimer >= blinkInterval)
        {
            blinkTimer = 0f;

            blinkState = !blinkState;

            // Exterior indicators
            SetIndicatorGroup(leftIndicators, blinkState);
            SetIndicatorGroup(rightIndicators, blinkState);

            // UI indicators
            SetUIIndicator(uiLeftIndicator, blinkState);
            SetUIIndicator(uiRightIndicator, blinkState);
        }
    }

    // =========================================================
    // INDICATOR GROUP
    // =========================================================

    private void SetIndicatorGroup(GameObject[] indicators, bool state)
    {
        if (indicators == null)
            return;

        foreach (GameObject indicator in indicators)
        {
            if (indicator != null)
                indicator.SetActive(state);
        }
    }

    // =========================================================
    // UI INDICATOR
    // =========================================================

    private void SetUIIndicator(GameObject indicator, bool state)
    {
        if (indicator != null)
            indicator.SetActive(state);
    }

    // =========================================================
    // OPTIONAL PUBLIC FUNCTIONS
    // =========================================================

    public bool IsHazardOn()
    {
        return hazardOn;
    }

    public bool IsLeftIndicatorOn()
    {
        return leftTurn;
    }

    public bool IsRightIndicatorOn()
    {
        return rightTurn;
    }
}