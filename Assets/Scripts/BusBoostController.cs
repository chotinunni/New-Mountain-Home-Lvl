using UnityEngine;
using UnityEngine.UI;

public class BusBoostController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusController3D busController;
    [SerializeField] private RectTransform boostNeedle;

    [Header("Boost Status Light")]
    [SerializeField] private Image boostStatusLight;

    [Header("Boost Active Light")]
    [SerializeField] private Image boostActiveLight;

    [Header("Status Light Colors")]
    [SerializeField] private Color readyColor = Color.green;
    [SerializeField] private Color finishedColor = Color.red;
    [SerializeField] private Color rechargeColor = Color.yellow;

    [Header("Boost Acceleration")]
    [SerializeField] private float extraAcceleration = 2f;

    [Header("Speed Limits")]
    [SerializeField] private float boostStopSpeed = 120f;
    [SerializeField] private float boostReactivateSpeed = 100f;

    [Header("Boost Time")]
    [SerializeField] private float boostDuration = 5f;
    [SerializeField] private float rechargeTime = 5f;

    [Header("Status Light Timing")]
    [SerializeField] private float redLightDuration = 2f;
    [SerializeField] private float yellowLightDuration = 3f;

    [Header("Active Light Blink")]
    [SerializeField] private float activeBlinkSpeed = 5f;

    [Header("Boost Meter")]
    [SerializeField] private float needleReadyAngle = -115f;
    [SerializeField] private float needleBoostAngle = 135f;
    [SerializeField] private float needleRechargeAngle = -145f;
    [SerializeField] private float needleSmooth = 1f;

    [Header("Boost Needle Movement")]
    [SerializeField] private float needleShakeAmount = 80f;
    [SerializeField] private float needleShakeSpeed = 30f;


    [Header("Interior Boost Light")]
    [SerializeField] private Light boostInteriorLight;

    [SerializeField] private float boostLightMaxIntensity = 5f;
    [SerializeField] private float boostLightSmooth = 4f;

    [Header("Interior Boost Status Lights")]
    [SerializeField] private Light boostReadyLight;
    [SerializeField] private Light boostFinishedLight;
    [SerializeField] private Light boostChargingLight;


    private Rigidbody busRigidbody;

    private float boostRemaining;
    private float rechargeTimer;

    private bool boostHeld;
    private bool recharging;

    private float currentNeedleAngle;

    private enum BoostStatus
    {
        Ready,
        FinishedRed,
        Recharging
    }

    private BoostStatus boostStatus;

    private float statusTimer;

    private void Start()
    {
        if (busController == null)
            busController = GetComponent<BusController3D>();

        busRigidbody = GetComponent<Rigidbody>();

        boostRemaining = boostDuration;

        currentNeedleAngle = needleReadyAngle;

        boostStatus = BoostStatus.Ready;

        UpdateNeedleImmediate(needleReadyAngle);

        SetReadyLight();

        if (boostActiveLight != null)
            boostActiveLight.enabled = false;
    }

    private void Update()
    {
        HandleKeyboard();
        HandleRecharge();
        CheckBoostSpeedLimit();
        UpdateBoostNeedle();
        UpdateStatusLight();
        UpdateBoostActiveLight();
        
        UpdateInteriorBoostLight();
        UpdateInteriorStatusLights();
    }


    private void UpdateInteriorBoostLight()
    {
        if (boostInteriorLight == null)
            return;

        float targetIntensity = boostHeld
            ? boostLightMaxIntensity
            : 0f;

        boostInteriorLight.intensity = Mathf.Lerp(
            boostInteriorLight.intensity,
            targetIntensity,
            boostLightSmooth * Time.deltaTime
        );
    }
    private void UpdateInteriorStatusLights()
    {
        if (boostReadyLight != null)
            boostReadyLight.enabled = boostStatus == BoostStatus.Ready;

        if (boostFinishedLight != null)
            boostFinishedLight.enabled = boostStatus == BoostStatus.FinishedRed;

        if (boostChargingLight != null)
            boostChargingLight.enabled = boostStatus == BoostStatus.Recharging;
    }
    private void CheckBoostSpeedLimit()
    {
        if (!boostHeld)
            return;

        if (busRigidbody == null)
            return;

        float speed = busRigidbody.linearVelocity.magnitude * 3.6f;

        if (speed >= boostStopSpeed)
        {
            boostHeld = false;

            if (boostActiveLight != null)
                boostActiveLight.enabled = false;

            Debug.Log("BOOST CUT OFF - SPEED LIMIT REACHED: " + speed.ToString("F1") + " KM/H");
        }
    }

    private void FixedUpdate()
    {
        ApplyBoostAcceleration();
    }

    private void HandleKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.E))
            BoostDown();

        if (Input.GetKeyUp(KeyCode.E))
            BoostUp();
    }

    private void ApplyBoostAcceleration()
    {
        if (busController == null || busRigidbody == null)
            return;

        if (!boostHeld)
            return;

        if (recharging)
            return;

        if (boostRemaining <= 0f)
            return;

        bool accelerating =
            busController.rawGasInput > 0.01f ||
            Input.GetKey(KeyCode.W);

        if (!accelerating)
            return;

        float speed =
            busRigidbody.linearVelocity.magnitude * 3.6f;

        // Hard boost speed limit
        if (speed >= boostStopSpeed)
        {
            boostHeld = false;

            if (boostActiveLight != null)
                boostActiveLight.enabled = false;

            return;
        }

        Vector3 boostForce =
            transform.forward *
            extraAcceleration *
            busRigidbody.mass;

        busRigidbody.AddForce(
            boostForce,
            ForceMode.Force
        );

        boostRemaining -= Time.fixedDeltaTime;

        // Boost fully consumed
        if (boostRemaining <= 0f)
        {
            boostRemaining = 0f;

            boostHeld = false;

            StartRecharge();
        }
    }

    private void HandleRecharge()
    {
        if (!recharging)
            return;

        rechargeTimer += Time.deltaTime;

        if (rechargeTimer >= rechargeTime)
        {
            rechargeTimer = rechargeTime;

            boostRemaining = boostDuration;

            recharging = false;

            boostStatus = BoostStatus.Ready;

            statusTimer = 0f;

            SetReadyLight();

            Debug.Log("BOOST READY");
        }
    }

    private void UpdateStatusLight()
    {
        if (boostStatusLight == null)
            return;

        statusTimer += Time.deltaTime;

        // RED
        if (boostStatus == BoostStatus.FinishedRed)
        {
            boostStatusLight.enabled = true;
            boostStatusLight.color = finishedColor;

            if (statusTimer >= redLightDuration)
            {
                boostStatus = BoostStatus.Recharging;

                statusTimer = 0f;

                boostStatusLight.enabled = true;
                boostStatusLight.color = rechargeColor;
            }

            return;
        }

        // YELLOW
        if (boostStatus == BoostStatus.Recharging)
        {
            boostStatusLight.enabled = true;
            boostStatusLight.color = rechargeColor;

            if (statusTimer >= yellowLightDuration)
            {
                boostStatus = BoostStatus.Ready;

                statusTimer = 0f;

                boostRemaining = boostDuration;

                recharging = false;

                SetReadyLight();

                Debug.Log("BOOST READY");
            }

            return;
        }

        // GREEN
        if (boostStatus == BoostStatus.Ready)
        {
            boostStatusLight.enabled = true;
            boostStatusLight.color = readyColor;
        }
    }

    private void UpdateBoostActiveLight()
    {
        if (boostActiveLight == null)
            return;

        if (!boostHeld)
        {
            boostActiveLight.enabled = false;
            return;
        }

        if (recharging)
        {
            boostActiveLight.enabled = false;
            return;
        }

        if (boostRemaining <= 0f)
        {
            boostActiveLight.enabled = false;
            return;
        }

        // Infinite blinking while boost is held
        float blink =
            Mathf.PingPong(
                Time.time * activeBlinkSpeed,
                1f
            );

        boostActiveLight.enabled = blink > 0.5f;
    }

    private void UpdateBoostNeedle()
    {
        if (boostNeedle == null)
            return;

        float targetAngle;

        if (boostHeld &&
            !recharging &&
            boostRemaining > 0f)
        {
            float shake =
                Mathf.Sin(
                    Time.time *
                    needleShakeSpeed
                ) *
                needleShakeAmount;

            targetAngle =
                needleBoostAngle +
                shake;
        }
        else if (recharging)
        {
            targetAngle =
                needleRechargeAngle;
        }
        else
        {
            targetAngle =
                needleReadyAngle;
        }

        currentNeedleAngle =
            Mathf.Lerp(
                currentNeedleAngle,
                targetAngle,
                needleSmooth *
                Time.deltaTime
            );

        boostNeedle.localRotation =
            Quaternion.Euler(
                0f,
                0f,
                -currentNeedleAngle
            );
    }

    public void BoostDown()
    {
        if (recharging)
            return;

        if (boostRemaining <= 0f)
            return;

        if (busRigidbody == null)
            return;

        float speed =
            busRigidbody.linearVelocity.magnitude *
            3.6f;

        if (speed > boostReactivateSpeed)
            return;

        boostHeld = true;

        boostStatus = BoostStatus.Ready;

        Debug.Log("BOOST ON");
    }

    public void BoostUp()
    {
        boostHeld = false;

        if (boostActiveLight != null)
            boostActiveLight.enabled = false;

        Debug.Log("BOOST OFF");
    }

    private void StartRecharge()
    {
        recharging = true;

        rechargeTimer = 0f;

        boostHeld = false;

        // Start RED phase
        boostStatus = BoostStatus.FinishedRed;

        statusTimer = 0f;

        if (boostStatusLight != null)
        {
            boostStatusLight.enabled = true;
            boostStatusLight.color = finishedColor;
        }

        if (boostActiveLight != null)
            boostActiveLight.enabled = false;

        Debug.Log("BOOST FINISHED - RED");
    }

    private void SetReadyLight()
    {
        if (boostStatusLight == null)
            return;

        boostStatusLight.enabled = true;
        boostStatusLight.color = readyColor;
    }

    private void UpdateNeedleImmediate(float angle)
    {
        if (boostNeedle == null)
            return;

        boostNeedle.localRotation =
            Quaternion.Euler(
                0f,
                0f,
                angle
            );
    }

    public float GetBoostPercent()
    {
        return boostRemaining /
               boostDuration;
    }

    public bool IsBoostActive()
    {
        return boostHeld &&
               !recharging &&
               boostRemaining > 0f;
    }

    public bool IsRecharging()
    {
        return recharging;
    }
}