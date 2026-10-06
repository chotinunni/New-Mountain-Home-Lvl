using UnityEngine;

public class BusBrakeStopAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusController3D busController;
    [SerializeField] private AudioSource brakeStopSound;

    [Header("Settings")]
    [SerializeField] private float maximumSpeedForStopSound = 40f;

    [SerializeField] private float fadeInSpeed = 8f;
    [SerializeField] private float fadeOutSpeed = 8f;

    [SerializeField] private float volume = 1f;

    [Header("Keyboard Brake")]
    [SerializeField] private KeyCode brakeKey = KeyCode.S;

    private void Awake()
    {
        if (busController == null)
            busController = GetComponent<BusController3D>();
    }

    private void Start()
    {
        if (brakeStopSound != null)
        {
            brakeStopSound.playOnAwake = false;
            brakeStopSound.loop = true;
            brakeStopSound.volume = 0f;
        }
    }

    private void Update()
    {
        if (busController == null || brakeStopSound == null)
            return;

        UpdateBrakeSound();
    }

    private void UpdateBrakeSound()
    {
        // -----------------------------------------------------
        // SPEED
        // -----------------------------------------------------

        float speed = busController.GetCurrentSpeedKMH();


        // -----------------------------------------------------
        // BRAKE
        // -----------------------------------------------------

        bool brakePressed =
            busController.isBraking ||
            Input.GetKey(brakeKey);


        // -----------------------------------------------------
        // PLAY CONDITION
        // -----------------------------------------------------

        bool shouldPlay =
            brakePressed &&
            speed > 0.5f &&
            speed <= maximumSpeedForStopSound;


        // -----------------------------------------------------
        // FADE IN
        // -----------------------------------------------------

        if (shouldPlay)
        {
            if (!brakeStopSound.isPlaying)
            {
                brakeStopSound.Play();
            }

            brakeStopSound.volume = Mathf.MoveTowards(
                brakeStopSound.volume,
                volume,
                fadeInSpeed * Time.deltaTime
            );
        }


        // -----------------------------------------------------
        // FADE OUT
        // -----------------------------------------------------

        else
        {
            brakeStopSound.volume = Mathf.MoveTowards(
                brakeStopSound.volume,
                0f,
                fadeOutSpeed * Time.deltaTime
            );

            if (brakeStopSound.volume <= 0.001f)
            {
                brakeStopSound.volume = 0f;

                if (brakeStopSound.isPlaying)
                    brakeStopSound.Stop();
            }
        }
    }

    // ---------------------------------------------------------
    // OPTIONAL UI BUTTON
    // ---------------------------------------------------------

    public void BrakePressed()
    {
        if (busController != null)
            busController.SetBraking(true);
    }

    public void BrakeReleased()
    {
        if (busController != null)
            busController.SetBraking(false);
    }

    // ---------------------------------------------------------
    // STOP SOUND
    // ---------------------------------------------------------

    public void StopSound()
    {
        if (brakeStopSound != null)
        {
            brakeStopSound.Stop();
            brakeStopSound.volume = 0f;
        }
    }
}