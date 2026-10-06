using UnityEngine;

public class BusBoostAudio : MonoBehaviour
{
    [Header("Boost Controller")]
    [SerializeField] private BusBoostController boostController;

    [Header("Boost Audio")]
    [SerializeField] private AudioSource boostSound;

    [Header("Volume")]
    [SerializeField] private float maxVolume = 1f;

    [Header("Fade")]
    [SerializeField] private float fadeInSpeed = 2.5f;
    [SerializeField] private float fadeOutSpeed = 3f;

    [Header("Keyboard")]
    [SerializeField] private KeyCode boostKey = KeyCode.E;

    private bool boostButtonHeld = false;

    private void Awake()
    {
        if (boostController == null)
            boostController = GetComponent<BusBoostController>();
    }

    private void Start()
    {
        if (boostSound != null)
        {
            boostSound.loop = true;
            boostSound.playOnAwake = false;
            boostSound.volume = 0f;
        }
    }

    private void Update()
    {
        if (boostController == null || boostSound == null)
            return;

        HandleKeyboardBoost();
        UpdateBoostSound();
    }

    // =========================================================
    // KEYBOARD BOOST
    // =========================================================

    private void HandleKeyboardBoost()
    {
        if (Input.GetKeyDown(boostKey))
        {
            BoostPressed();
        }

        if (Input.GetKeyUp(boostKey))
        {
            BoostReleased();
        }
    }

    // =========================================================
    // BOOST PRESSED
    // =========================================================

    public void BoostPressed()
    {
        boostButtonHeld = true;

        // Tell the actual boost controller
        boostController.BoostDown();
    }

    // =========================================================
    // BOOST RELEASED
    // =========================================================

    public void BoostReleased()
    {
        boostButtonHeld = false;

        // Tell the actual boost controller
        boostController.BoostUp();
    }

    // =========================================================
    // BOOST AUDIO
    // =========================================================

    private void UpdateBoostSound()
    {
        bool actualBoostActive = boostController.IsBoostActive();

        /*
         * Sound is allowed to start when:
         *
         * 1. Actual boost is active
         * OR
         * 2. Boost button is being held
         *
         * This means the sound can also start while the bus
         * is standing still.
         */

        bool shouldPlay = boostButtonHeld || actualBoostActive;

        if (shouldPlay)
        {
            if (!boostSound.isPlaying)
            {
                boostSound.volume = 0f;
                boostSound.Play();
            }

            // Gradually become louder
            boostSound.volume = Mathf.MoveTowards(
                boostSound.volume,
                maxVolume,
                fadeInSpeed * Time.deltaTime
            );
        }
        else
        {
            // Gradually become quieter
            boostSound.volume = Mathf.MoveTowards(
                boostSound.volume,
                0f,
                fadeOutSpeed * Time.deltaTime
            );

            if (boostSound.volume <= 0.001f)
            {
                boostSound.volume = 0f;

                if (boostSound.isPlaying)
                    boostSound.Stop();
            }
        }
    }

    // =========================================================
    // STOP
    // =========================================================

    public void StopBoostAudio()
    {
        boostButtonHeld = false;

        if (boostSound != null)
        {
            boostSound.Stop();
            boostSound.volume = 0f;
        }
    }
}