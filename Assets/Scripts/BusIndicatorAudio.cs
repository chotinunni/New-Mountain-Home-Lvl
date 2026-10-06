using UnityEngine;

public class BusIndicatorAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusIndicatorController indicatorController;
    [SerializeField] private AudioSource indicatorSound;

    [Header("Audio Settings")]
    [SerializeField] private float volume = 0.7f;

    private void Awake()
    {
        if (indicatorController == null)
            indicatorController = GetComponent<BusIndicatorController>();
    }

    private void Start()
    {
        if (indicatorSound != null)
        {
            indicatorSound.playOnAwake = false;
            indicatorSound.loop = true;
            indicatorSound.volume = volume;
        }
    }

    private void Update()
    {
        if (indicatorController == null || indicatorSound == null)
            return;

        UpdateIndicatorSound();
    }

    private void UpdateIndicatorSound()
    {
        bool leftOn = indicatorController.IsLeftIndicatorOn();
        bool rightOn = indicatorController.IsRightIndicatorOn();
        bool hazardOn = indicatorController.IsHazardOn();

        // Any indicator active
        bool indicatorActive =
            leftOn ||
            rightOn ||
            hazardOn;

        if (indicatorActive)
        {
            if (!indicatorSound.isPlaying)
            {
                indicatorSound.Play();
            }
        }
        else
        {
            if (indicatorSound.isPlaying)
            {
                indicatorSound.Stop();
            }
        }
    }

    public void StopIndicatorSound()
    {
        if (indicatorSound != null)
        {
            indicatorSound.Stop();
        }
    }
}