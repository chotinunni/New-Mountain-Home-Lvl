using UnityEngine;

public class BusEngineController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource engineStartAudio;
    [SerializeField] private AudioSource engineLoopAudio;

    [Header("Ignition")]
    [SerializeField] private KeyCode ignitionKey = KeyCode.K;

    [Header("Bus Controller")]
    [SerializeField] private BusController3D busController;

    private bool engineOn = false;

    private void Start()
    {
        if (busController == null)
            busController = GetComponent<BusController3D>();

        // Make sure engine starts OFF
        engineOn = false;

        StopEngineSounds();
    }

    private void Update()
    {
        // Keyboard ignition
        if (Input.GetKeyDown(ignitionKey))
        {
            ToggleEngine();
        }
    }

    // =========================================================
    // TOGGLE ENGINE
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

        Debug.Log("BUS ENGINE ON");

        // Play engine starting sound once
        if (engineStartAudio != null)
        {
            engineStartAudio.Stop();
            engineStartAudio.Play();
        }

        // Start engine loop
        if (engineLoopAudio != null)
        {
            engineLoopAudio.loop = true;

            // Small delay so starter sound can begin first
            Invoke(nameof(StartEngineLoop), 0.5f);
        }
    }

    private void StartEngineLoop()
    {
        if (!engineOn)
            return;

        if (engineLoopAudio != null && !engineLoopAudio.isPlaying)
        {
            engineLoopAudio.loop = true;
            engineLoopAudio.Play();
        }
    }

    // =========================================================
    // ENGINE OFF
    // =========================================================

    public void TurnEngineOff()
    {
        if (!engineOn)
            return;

        engineOn = false;

        Debug.Log("BUS ENGINE OFF");

        CancelInvoke(nameof(StartEngineLoop));

        StopEngineSounds();
    }

    // =========================================================
    // STOP ALL ENGINE SOUNDS
    // =========================================================

    private void StopEngineSounds()
    {
        if (engineStartAudio != null)
            engineStartAudio.Stop();

        if (engineLoopAudio != null)
            engineLoopAudio.Stop();
    }

    // =========================================================
    // STATUS
    // =========================================================

    public bool IsEngineOn()
    {
        return engineOn;
    }
}