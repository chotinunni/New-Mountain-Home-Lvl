using UnityEngine;

public class BusAudioController : MonoBehaviour
{
    // =========================================================
    // AUDIO SOURCES
    // =========================================================

    [Header("ENGINE AUDIO")]

    public AudioSource EngineStart;

    public AudioSource EngineAudio;

    public AudioSource EngineIdle;


    [Header("REVERSE")]

    public AudioSource ReverseBeep;


    // =========================================================
    // SPEED
    // =========================================================

    [Header("BUS SPEED")]

    [Tooltip("Use the same top speed as your BusController3D.")]
    public float maxVehicleSpeed = 140f;


    // =========================================================
    // ENGINE PITCH
    // =========================================================

    [Header("ENGINE PITCH")]

    public float idlePitch = 0.75f;

    public float runningMinPitch = 0.85f;

    public float runningMaxPitch = 1.55f;

    public float boostMaxPitch = 1.85f;


    // =========================================================
    // ENGINE VOLUME
    // =========================================================

    [Header("ENGINE VOLUME")]

    public float idleVolume = 0.35f;

    public float runningMinVolume = 0.08f;

    public float runningMaxVolume = 1.0f;

    public float boostVolume = 1.15f;

    public float reverseVolume = 0.6f;


    // =========================================================
    // SMOOTHING
    // =========================================================

    [Header("SMOOTHING")]

    public float pitchSmooth = 6f;

    public float volumeSmooth = 8f;


    // =========================================================
    // ENGINE KEY
    // =========================================================

    [Header("ENGINE KEY")]

    public KeyCode engineKey = KeyCode.K;

    public bool engineOn = false;


    // =========================================================
    // BUS REFERENCES
    // =========================================================

    private BusController3D bus;

    private Rigidbody rb;


    // =========================================================
    // STARTING
    // =========================================================

    private bool engineStarting = false;


    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        bus = GetComponent<BusController3D>();

        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            rb = GetComponentInParent<Rigidbody>();
        }
    }


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        SetupAudio();

        TurnEverythingOff();
    }


    // =========================================================
    // SETUP
    // =========================================================

    private void SetupAudio()
    {
        // -----------------------------------------------------
        // START
        // -----------------------------------------------------

        if (EngineStart != null)
        {
            EngineStart.playOnAwake = false;
            EngineStart.loop = false;
            EngineStart.volume = 1f;
        }


        // -----------------------------------------------------
        // RUNNING ENGINE
        // -----------------------------------------------------

        if (EngineAudio != null)
        {
            EngineAudio.playOnAwake = false;
            EngineAudio.loop = true;

            EngineAudio.volume = 0f;
            EngineAudio.pitch = runningMinPitch;
        }


        // -----------------------------------------------------
        // IDLE ENGINE
        // -----------------------------------------------------

        if (EngineIdle != null)
        {
            EngineIdle.playOnAwake = false;
            EngineIdle.loop = true;

            EngineIdle.volume = 0f;
            EngineIdle.pitch = idlePitch;
        }


        // -----------------------------------------------------
        // REVERSE
        // -----------------------------------------------------

        if (ReverseBeep != null)
        {
            ReverseBeep.playOnAwake = false;
            ReverseBeep.loop = true;

            ReverseBeep.volume = reverseVolume;
        }
    }


    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        HandleEngineKey();

        if (!engineOn)
            return;

        UpdateEngineSound();

        HandleReverseBeep();
    }


    // =========================================================
    // ENGINE KEY
    // =========================================================

    private void HandleEngineKey()
    {
        if (Input.GetKeyDown(engineKey))
        {
            ToggleEngine();
        }
    }


    // =========================================================
    // TOGGLE
    // =========================================================

    public void ToggleEngine()
    {
        if (engineOn)
        {
            TurnEngineOff();
        }
        else
        {
            TurnEngineOn();
        }
    }


    // =========================================================
    // ENGINE ON
    // =========================================================

    public void TurnEngineOn()
    {
        if (engineOn)
            return;

        engineOn = true;

        engineStarting = true;


        // -----------------------------------------------------
        // START SOUND
        // -----------------------------------------------------

        if (EngineStart != null)
        {
            EngineStart.Stop();

            EngineStart.Play();
        }


        // -----------------------------------------------------
        // RUNNING ENGINE
        // -----------------------------------------------------

        if (EngineAudio != null)
        {
            EngineAudio.Stop();

            EngineAudio.loop = true;

            EngineAudio.volume = 0f;

            EngineAudio.pitch = runningMinPitch;

            EngineAudio.Play();
        }


        // -----------------------------------------------------
        // IDLE ENGINE
        // -----------------------------------------------------

        if (EngineIdle != null)
        {
            EngineIdle.Stop();

            EngineIdle.loop = true;

            EngineIdle.volume = 0f;

            EngineIdle.pitch = idlePitch;

            EngineIdle.Play();
        }


        // -----------------------------------------------------
        // WAIT FOR START SOUND
        // -----------------------------------------------------

        CancelInvoke(nameof(FinishEngineStart));

        float startLength = 0f;

        if (EngineStart != null &&
            EngineStart.clip != null)
        {
            startLength = EngineStart.clip.length;
        }

        if (startLength > 0f)
        {
            Invoke(
                nameof(FinishEngineStart),
                startLength
            );
        }
        else
        {
            engineStarting = false;
        }
    }


    // =========================================================
    // FINISH START
    // =========================================================

    private void FinishEngineStart()
    {
        if (!engineOn)
            return;

        engineStarting = false;
    }


    // =========================================================
    // ENGINE OFF
    // =========================================================

    public void TurnEngineOff()
    {
        engineOn = false;

        engineStarting = false;

        CancelInvoke(nameof(FinishEngineStart));

        TurnEverythingOff();
    }


    // =========================================================
    // STOP ALL
    // =========================================================

    private void TurnEverythingOff()
    {
        if (EngineStart != null)
            EngineStart.Stop();


        if (EngineAudio != null)
        {
            EngineAudio.Stop();

            EngineAudio.volume = 0f;
        }


        if (EngineIdle != null)
        {
            EngineIdle.Stop();

            EngineIdle.volume = 0f;
        }


        if (ReverseBeep != null)
            ReverseBeep.Stop();
    }


    // =========================================================
    // ENGINE SOUND
    // =========================================================

    private void UpdateEngineSound()
    {
        if (bus == null)
            return;

        if (rb == null)
            return;


        // =====================================================
        // ACCELERATOR
        // =====================================================

        float throttle = Mathf.Abs(bus.rawGasInput);


        // Keyboard fallback

        if (Input.GetKey(KeyCode.W))
        {
            throttle = 1f;
        }

        if (Input.GetKey(KeyCode.S))
        {
            throttle = 1f;
        }


        throttle = Mathf.Clamp01(throttle);


        // =====================================================
        // SPEED
        // =====================================================

        float speed =
            rb.linearVelocity.magnitude * 3.6f;


        float speedFactor = Mathf.InverseLerp(
            0f,
            maxVehicleSpeed,
            speed
        );

        speedFactor = Mathf.Clamp01(speedFactor);


        // =====================================================
        // BOOST
        // =====================================================

        bool boostActive = false;

        if (bus.boostMultiplier > 1.01f)
        {
            boostActive = true;
        }


        // =====================================================
        // IDLE VOLUME
        // =====================================================

        float targetIdleVolume =
            Mathf.Lerp(
                idleVolume,
                0f,
                throttle
            );


        // When moving, slightly reduce idle

        if (speed > 5f)
        {
            targetIdleVolume *=
                Mathf.Lerp(
                    1f,
                    0.45f,
                    speedFactor
                );
        }


        // =====================================================
        // RUNNING ENGINE VOLUME
        // =====================================================

        float targetEngineVolume =
            Mathf.Lerp(
                runningMinVolume,
                runningMaxVolume,
                throttle
            );


        // Moving bus always has some running sound

        if (speed > 5f)
        {
            float movementVolume =
                Mathf.Lerp(
                    0f,
                    0.30f,
                    speedFactor
                );

            targetEngineVolume =
                Mathf.Max(
                    targetEngineVolume,
                    movementVolume
                );
        }


        // =====================================================
        // BOOST VOLUME
        // =====================================================

        if (boostActive)
        {
            targetEngineVolume =
                Mathf.Lerp(
                    targetEngineVolume,
                    boostVolume,
                    0.85f
                );
        }


        // =====================================================
        // ENGINE PITCH
        // =====================================================

        float targetPitch =
            Mathf.Lerp(
                runningMinPitch,
                runningMaxPitch,
                throttle
            );


        // Add speed RPM

        targetPitch +=
            Mathf.Lerp(
                0f,
                0.20f,
                speedFactor
            );


        // =====================================================
        // BOOST PITCH
        // =====================================================

        if (boostActive)
        {
            targetPitch =
                Mathf.Lerp(
                    targetPitch,
                    boostMaxPitch,
                    0.80f
                );
        }


        // =====================================================
        // IDLE AUDIO
        // =====================================================

        if (EngineIdle != null)
        {
            EngineIdle.volume =
                Mathf.Lerp(
                    EngineIdle.volume,
                    targetIdleVolume,
                    volumeSmooth * Time.deltaTime
                );

            EngineIdle.pitch =
                Mathf.Lerp(
                    EngineIdle.pitch,
                    idlePitch,
                    pitchSmooth * Time.deltaTime
                );
        }


        // =====================================================
        // RUNNING AUDIO
        // =====================================================

        if (EngineAudio != null)
        {
            EngineAudio.volume =
                Mathf.Lerp(
                    EngineAudio.volume,
                    targetEngineVolume,
                    volumeSmooth * Time.deltaTime
                );

            EngineAudio.pitch =
                Mathf.Lerp(
                    EngineAudio.pitch,
                    targetPitch,
                    pitchSmooth * Time.deltaTime
                );
        }
    }


    // =========================================================
    // REVERSE BEEP
    // =========================================================

    private void HandleReverseBeep()
    {
        if (ReverseBeep == null)
            return;

        if (bus == null)
            return;


        // Your BusController3D uses currentGear
        // instead of InReverse.

        bool isReverse =
            bus.currentGear == BusController3D.Gear.Reverse;


        if (isReverse)
        {
            if (!ReverseBeep.isPlaying)
            {
                ReverseBeep.volume = reverseVolume;

                ReverseBeep.Play();
            }
        }
        else
        {
            if (ReverseBeep.isPlaying)
            {
                ReverseBeep.Stop();
            }
        }
    }


    // =========================================================
    // UI ENGINE BUTTON
    // =========================================================

    public void EngineKeyButton()
    {
        ToggleEngine();
    }


    // =========================================================
    // ENGINE STATUS
    // =========================================================

    public bool IsEngineOn()
    {
        return engineOn;
    }
}