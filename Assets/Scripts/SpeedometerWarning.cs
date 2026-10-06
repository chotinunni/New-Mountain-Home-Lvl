using UnityEngine;
using UnityEngine.UI;

public class SpeeometerWarning : MonoBehaviour
{
    [Header("Bus")]
    [SerializeField] private BusController3D busController;

    [Header("Speedometer Number Images")]
    [SerializeField] private Image whiteNumbers;
    [SerializeField] private Image yellowNumbers;
    [SerializeField] private Image redNumbers;

    [Header("Speed Limits")]
    [SerializeField] private float yellowSpeed = 80f;
    [SerializeField] private float redSpeed = 100f;

    [Header("Blink Settings")]
    [SerializeField] private float yellowBlinkSpeed = 3f;
    [SerializeField] private float redBlinkSpeed = 6f;

    private void Start()
    {
        // Keep all three images visible at the beginning
        if (whiteNumbers != null)
            whiteNumbers.enabled = true;

        if (yellowNumbers != null)
            yellowNumbers.enabled = true;

        if (redNumbers != null)
            redNumbers.enabled = true;
    }

    private void Update()
    {
        if (busController == null)
            return;

        float speed = busController.GetCurrentSpeedKMH();

        // --------------------------------
        // WHITE NUMBERS
        // Always visible
        // --------------------------------
        if (whiteNumbers != null)
            whiteNumbers.enabled = true;


        // --------------------------------
        // YELLOW NUMBERS
        // Blink continuously above 80
        // --------------------------------
        if (yellowNumbers != null)
        {
            if (speed >= yellowSpeed && speed < redSpeed)
            {
                float blink = Mathf.PingPong(Time.time * yellowBlinkSpeed, 1f);

                yellowNumbers.enabled = blink > 0.5f;
            }
            else
            {
                // Keep yellow image visible when not blinking
                yellowNumbers.enabled = true;
            }
        }


        // --------------------------------
        // RED NUMBERS
        // Blink continuously above 100
        // --------------------------------
        if (redNumbers != null)
        {
            if (speed >= redSpeed)
            {
                float blink = Mathf.PingPong(Time.time * redBlinkSpeed, 1f);

                redNumbers.enabled = blink > 0.5f;
            }
            else
            {
                // Keep red image visible
                redNumbers.enabled = true;
            }
        }
    }
}