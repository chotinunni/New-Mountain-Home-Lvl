using UnityEngine;

public class BusAudioVolumeController : MonoBehaviour
{
    [Header("Bus Controller")]
    [SerializeField] private BusController3D busController;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource engineStartSource;
    [SerializeField] private AudioSource engineIdleSource;
    [SerializeField] private AudioSource engineRunningSource;

    [Header("Engine Key")]
    [SerializeField] private KeyCode engineKey = KeyCode.K;
    [SerializeField] private bool engineKeyOn = false;

    [Header("Idle Sound")]
    [SerializeField] private float idleVolume = 0.8f;
    [SerializeField] private float idlePitch = 0.85f;

    [Header("Running Engine")]
    [SerializeField] private float runningMinVolume = 0.05f;
    [SerializeField] private float runningMaxVolume = 1.0f;

    [SerializeField] private float runningMinPitch = 0.85f;
    [SerializeField] private float runningMaxPitch = 1.45f;

    [Header("Boost Sound")]
    [SerializeField] private float boostPitch = 1.75f;
    [SerializeField] private float boostVolume = 1.2f;

    [Header("Smoothing")]
    [SerializeField] private float volumeSmooth = 8f;
    [SerializeField] private float pitchSmooth = 8f;

    [Header("Accelerator")]
    [SerializeField] private bool keyboardW = true;

    private bool startingEngine = false;

    private void Awake()
    {
        if (busController == null)
            busController = GetComponent<BusController3D>();
    }

    private void Start()
    {
        StopAllAudio();
    }

    private void Update()
    {
        HandleEngineKey();

        if (!engineKeyOn)
            return;

        UpdateEngineAudio();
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

    public void ToggleEngine()
    {
        if (engineKeyOn)
            TurnEngineOff();
        else
            TurnEngineOn();
    }

    // =========================================================
    // ENGINE ON
    // =========================================================

    public void TurnEngineOn()
    {
        if (engineKeyOn)
            return;

        engineKeyOn = true;
        startingEngine = true;

        // -------------------------
        // START SOUND
        // -------------------------

        if (engineStartSource != null)
        {
            engineStartSource.Stop();
            engineStartSource.volume = 1f;
            engineStartSource.Play();
        }

        // -------------------------
        // IDLE SOUND
        // -------------------------

        if (engineIdleSource != null)
        {
            engineIdleSource.loop = true;
            engineIdleSource.volume = 0f;
            engineIdleSource.pitch = idlePitch;

            if (!engineIdleSource.isPlaying)
                engineIdleSource.Play();
        }

        // -------------------------
        // RUNNING SOUND
        // -------------------------

        if (engineRunningSource != null)
        {
            engineRunningSource.loop = true;
            engineRunningSource.volume = 0f;
            engineRunningSource.pitch = runningMinPitch;

            if (!engineRunningSource.isPlaying)
                engineRunningSource.Play();
        }

        Invoke(nameof(FinishEngineStarting), GetStartSoundLength());
    }

    private float GetStartSoundLength()
    {
        if (engineStartSource != null &&
            engineStartSource.clip != null)
        {
            return engineStartSource.clip.length;
        }

        return 0f;
    }

    private void FinishEngineStarting()
    {
        if (!engineKeyOn)
            return;

        startingEngine = false;
    }

    // =========================================================
    // ENGINE OFF
    // =========================================================

    public void TurnEngineOff()
    {
        engineKeyOn = false;
        startingEngine = false;

        CancelInvoke(nameof(FinishEngineStarting));

        StopAllAudio();
    }

    private void StopAllAudio()
    {
        if (engineStartSource != null)
            engineStartSource.Stop();

        if (engineIdleSource != null)
        {
            engineIdleSource.Stop();
            engineIdleSource.volume = 0f;
        }

        if (engineRunningSource != null)
        {
            engineRunningSource.Stop();
            engineRunningSource.volume = 0f;
        }
    }

    // =========================================================
    // ENGINE AUDIO
    // =========================================================

    private void UpdateEngineAudio()
    {
        if (busController == null)
            return;

        if (engineIdleSource == null ||
            engineRunningSource == null)
            return;

        // =====================================================
        // GET ACCELERATOR
        // =====================================================

        float throttle = Mathf.Clamp01(busController.rawGasInput);

        // Keyboard W support
        if (keyboardW && Input.GetKey(KeyCode.W))
        {
            throttle = 1f;
        }

        // =====================================================
        // BOOST
        // =====================================================

        bool boostActive = false;

        if (busController.boostMultiplier > 1.01f)
        {
            boostActive = true;
        }

        // =====================================================
        // IDLE SOUND
        // =====================================================

        // Accelerator 0   -> idle loud
        // Accelerator 1   -> idle almost silent

        float idleTargetVolume =
            Mathf.Lerp(idleVolume, 0f, throttle);

        // =====================================================
        // RUNNING ENGINE
        // =====================================================

        // Keep running sound almost silent at idle.
        // Increase volume with accelerator.

        float runningTargetVolume =
            Mathf.Lerp(
                runningMinVolume,
                runningMaxVolume,
                throttle
            );

        // Pitch follows accelerator.
        float runningTargetPitch =
            Mathf.Lerp(
                runningMinPitch,
                runningMaxPitch,
                throttle
            );

        // =====================================================
        // BOOST
        // =====================================================

        if (boostActive)
        {
            runningTargetVolume = boostVolume;

            runningTargetPitch = Mathf.Lerp(
                runningTargetPitch,
                boostPitch,
                0.8f
            );

            // Completely reduce idle during boost
            idleTargetVolume = 0f;
        }

        // =====================================================
        // APPLY IDLE
        // =====================================================

        engineIdleSource.volume = Mathf.Lerp(
            engineIdleSource.volume,
            idleTargetVolume,
            volumeSmooth * Time.deltaTime
        );

        engineIdleSource.pitch = Mathf.Lerp(
            engineIdleSource.pitch,
            idlePitch,
            pitchSmooth * Time.deltaTime
        );

        // =====================================================
        // APPLY RUNNING ENGINE
        // =====================================================

        engineRunningSource.volume = Mathf.Lerp(
            engineRunningSource.volume,
            runningTargetVolume,
            volumeSmooth * Time.deltaTime
        );

        engineRunningSource.pitch = Mathf.Lerp(
            engineRunningSource.pitch,
            runningTargetPitch,
            pitchSmooth * Time.deltaTime
        );
    }

    // =========================================================
    // UI BUTTON
    // =========================================================

    public void EngineKeyButton()
    {
        ToggleEngine();
    }

    // =========================================================
    // PUBLIC STATUS
    // =========================================================

    public bool IsEngineOn()
    {
        return engineKeyOn;
    }
}