



using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro; // 1. Added for TextMeshPro support

[RequireComponent(typeof(Rigidbody))]
public class BusController3D : MonoBehaviour
{
    public enum Gear { Reverse, Drive }

    [System.Serializable]
    public struct WheelInfo
    {
        public WheelCollider leftWheel;
        public WheelCollider rightWheel;
        public bool isMotorAxle;
        public bool isSteeringAxle;
        public Transform leftVisualMesh;
        public Transform rightVisualMesh;
    }

    [Header("Axle Architecture")]
    [SerializeField] private List<WheelInfo> _axleInfos;

    [Header("Engine Properties")]
    public float maxMotorTorque = 9500f;
    public float topSpeedLimitRPM = 4500f;
    public float maxSteerAngle = 28f;
    public float brakeTorque = 12000f;

    [Header("Transmission Status")]
    public Gear currentGear = Gear.Drive;

    [Header("Gear Handle UI Sync")]
    [SerializeField] private Slider gearSlider;

    [Header("Speedometer UI Sync")] // 2. New UI references
    [SerializeField] private TextMeshProUGUI speedText;   // Drag your TMP text element here
    [SerializeField] private RectTransform analogNeedle;  // Optional: Drag your UI needle asset here
    [SerializeField] private float maxSpeedGauge = 140f;  // Top speed mapped to the dial
    [SerializeField] private float minNeedleAngle = 115f; // Rotation angle at 0 KM/H
    [SerializeField] private float maxNeedleAngle = -115f;  // Rotation angle at Max Speed

    [Header("Bus Lighting System")]
    [SerializeField] private GameObject[] frontHeadlights;
    [SerializeField] private GameObject[] rearBrakelights;
    [SerializeField] private GameObject[] rearBacklights;

    [Header("Mobile Input")]
    [HideInInspector] public float rawGasInput = 0f;
    [HideInInspector] public float steeringInput = 0f;
    [HideInInspector] public bool isBraking = false;
    [HideInInspector] public float boostMultiplier = 1f;



    [Header("Inspector Display")]
    [SerializeField] private float _currentSpeedKMH;

    [Header("Engine RPM / Throttle Output")]
    [SerializeField] private float _engineThrottleRPM;
    public float idleRPM = 800f;       // Engine revs at idle
    public float maxEngineRPM = 6000f;  // Maximum revs at full throttle
    public float rpmRevSpeed = 5f;     // How fast the needle jumps up/down


    [Header("Lights Controller")]
    [SerializeField] private GameObject _lightsGroup;

    [Header("Engine State")]
    [SerializeField] private BusEngineController engineController;

    private Rigidbody _busRigidbody;
    internal float maxSpeed;

    public bool InReverse { get; internal set; }

    private void Start()
    {
        if (engineController == null)
            engineController = GetComponent<BusEngineController>();


        if (_lightsGroup != null)
            _lightsGroup.SetActive(true);

        _busRigidbody = GetComponent<Rigidbody>();

        if (_busRigidbody != null)
        {
            _busRigidbody.mass = 2200f;
            _busRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            _busRigidbody.centerOfMass = new Vector3(-1.5f, 0f, 0f);
        }

        SetLightGroupActive(frontHeadlights, true);
        // SetLightGroupActive(rearBrakelights, true);
        SetLightGroupActive(rearBacklights, true);

        SyncSliderVisuals();
    }

    private void Update()
    {

        if (_busRigidbody != null)
            _currentSpeedKMH = _busRigidbody.linearVelocity.magnitude * 3.6f;

        if (Input.GetKeyDown(KeyCode.Q))
            ToggleGear();

        // 3. Keep the UI display updating every frame
        UpdateSpeedometerUI();
    }

    // 4. Added UI Update helper function
    private void UpdateSpeedometerUI()
    {
        // Update Digital Numbers
        if (speedText != null)
        {
            speedText.text = Mathf.RoundToInt(_currentSpeedKMH).ToString() + " KM/H";
        }

        // Update Rotating Dial Needle (If you are using one)
        if (analogNeedle != null)
        {
            float speedRatio = Mathf.Clamp01(_currentSpeedKMH / maxSpeedGauge);
            float targetAngle = Mathf.Lerp(minNeedleAngle, maxNeedleAngle, speedRatio);

            analogNeedle.localRotation = Quaternion.Euler(0f, 0f, targetAngle);
        }
    }

    private void ToggleGear()
    {
        currentGear = currentGear == Gear.Drive ? Gear.Reverse : Gear.Drive;
        SyncSliderVisuals();
    }

    private void FixedUpdate()
    {
        bool engineOn = engineController == null || engineController.IsEngineOn();

        float keyboardForwardInput = Input.GetKey(KeyCode.W) ? 1f : 0f;

        float activeGasInput = engineOn
            ? Mathf.Max(rawGasInput, keyboardForwardInput)
            : 0f;

        float keyboardSteer = 0f;

        if (Input.GetKey(KeyCode.D))
            keyboardSteer = 1f;

        if (Input.GetKey(KeyCode.A))
            keyboardSteer = -1f;

        float activeSteeringInput = steeringInput;

        if (Mathf.Abs(keyboardSteer) > 0.01f)
            activeSteeringInput = keyboardSteer;

        bool keyboardBrake = Input.GetKey(KeyCode.S);
        bool activeBrakingState = isBraking || keyboardBrake;

        float speedFactor = Mathf.Clamp01(_currentSpeedKMH / 120f);
        float dynamicSteerAngle = Mathf.Lerp(maxSteerAngle, 12f, speedFactor);
        float currentSteerAngle = dynamicSteerAngle * activeSteeringInput;

        float calculatedMotorInput = 0f;

        if (currentGear == Gear.Drive)
            calculatedMotorInput = activeGasInput;
        else if (currentGear == Gear.Reverse)
            calculatedMotorInput = -activeGasInput;

        foreach (WheelInfo axle in _axleInfos)
        {
            if (axle.isSteeringAxle)
            {
                if (axle.leftWheel != null)
                    axle.leftWheel.steerAngle = currentSteerAngle;

                if (axle.rightWheel != null)
                    axle.rightWheel.steerAngle = currentSteerAngle;
            }

            if (axle.isMotorAxle)
            {
                ApplyWheelTorque(axle.leftWheel, calculatedMotorInput, activeBrakingState);
                ApplyWheelTorque(axle.rightWheel, calculatedMotorInput, activeBrakingState);
            }
            else
            {
                ApplyBrakeOnly(axle.leftWheel, activeBrakingState);
                ApplyBrakeOnly(axle.rightWheel, activeBrakingState);
            }

            UpdateWheelVisuals(axle.leftWheel, axle.leftVisualMesh);
            UpdateWheelVisuals(axle.rightWheel, axle.rightVisualMesh);
        }

        bool frontLightsActive = currentGear == Gear.Drive;
        SetLightGroupActive(frontHeadlights, frontLightsActive);

        bool backLightsActive = currentGear == Gear.Reverse;
        SetLightGroupActive(rearBacklights, backLightsActive);

        bool brakeLightsActive = activeBrakingState;
        SetLightGroupActive(rearBrakelights, brakeLightsActive);
    }

    private void ApplyWheelTorque(WheelCollider wheel, float motorInput, bool brakeState)
    {
        if (wheel == null)
            return;

        if (Mathf.Abs(wheel.rpm) > topSpeedLimitRPM)
        {
            wheel.motorTorque = 0f;
            return;
        }

        if (brakeState)
        {
            wheel.motorTorque = 0f;
            wheel.brakeTorque = brakeTorque;
        }
        else if (Mathf.Abs(motorInput) > 0.05f)
        {
            // wheel.motorTorque = motorInput * maxMotorTorque;
            wheel.motorTorque = motorInput * maxMotorTorque * boostMultiplier;
            wheel.brakeTorque = 0f;
        }
        else
        {
            wheel.motorTorque = 0f;
            wheel.brakeTorque = brakeTorque * 0.05f;
        }
    }

    private void ApplyBrakeOnly(WheelCollider wheel, bool brakeState)
    {
        if (wheel == null)
            return;

        wheel.brakeTorque = brakeState ? brakeTorque : 0f;
    }

    private void UpdateWheelVisuals(WheelCollider collider, Transform visualTransform)
    {
        if (collider == null || visualTransform == null)
            return;

        Vector3 position;
        Quaternion rotation;

        collider.GetWorldPose(out position, out rotation);

        visualTransform.position = position;
        visualTransform.rotation = rotation;
    }

    private void SetLightGroupActive(GameObject[] lightGroup, bool state)
    {
        if (lightGroup == null)
            return;

        foreach (GameObject lt in lightGroup)
        {
            if (lt != null && lt.activeSelf != state)
                lt.SetActive(state);
        }
    }

    private void SyncSliderVisuals()
    {
        if (gearSlider == null)
            return;

        gearSlider.value = currentGear == Gear.Reverse ? 0f : 1f;
    }

    public void SetMotorInput(float amount)
    {
        rawGasInput = Mathf.Clamp01(amount);
    }

    public void SetSteeringInput(float amount)
    {
        steeringInput = amount;
    }

    public void SetBraking(bool state)
    {
        isBraking = state;
    }

    public void SetBrakeInput(bool state)
    {
        isBraking = state;
    }

    public void SetGearFromSlider(float sliderValue)
    {
        if (sliderValue < 0.5f)
        {
            currentGear = Gear.Reverse;
        }
        else
        {
            currentGear = Gear.Drive;
        }

        SyncSliderVisuals();
    }
    public float GetSpeedKMH()
    {
        return _currentSpeedKMH;
    }


    public float GetCurrentSpeedKMH()
    {
        return _currentSpeedKMH;
    }
}
