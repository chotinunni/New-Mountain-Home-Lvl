using UnityEngine;
using UnityEngine.UI;

public class SpeedometerIndicatorUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusController3D busController;

    [Tooltip("7 UI Images from lowest speed to highest speed.")]
    [SerializeField] private Image[] speedLights = new Image[7];

    [Header("Speed Settings")]
    [SerializeField] private float[] speedPoints =
    {
        20f,
        40f,
        60f,
        80f,
        100f,
        120f,
        140f
    };

    [Header("Brightness")]
    [SerializeField] private float offAlpha = 0f;
    [SerializeField] private float maxAlpha = 1f;

    [Tooltip("How smoothly the lights increase/decrease.")]
    [SerializeField] private float fadeSpeed = 5f;

    private float[] currentAlpha = new float[7];

    private void Start()
    {
        if (speedLights == null)
            return;

        for (int i = 0; i < speedLights.Length; i++)
        {
            currentAlpha[i] = 0f;

            if (speedLights[i] != null)
            {
                Color color = speedLights[i].color;
                color.a = 0f;
                speedLights[i].color = color;
            }
        }
    }

    private void Update()
    {
        if (busController == null)
            return;

        float speed = GetSpeed();

        for (int i = 0; i < speedLights.Length && i < speedPoints.Length; i++)
        {
            if (speedLights[i] == null)
                continue;

            float targetAlpha;

            if (speed >= speedPoints[i])
            {
                targetAlpha = maxAlpha;
            }
            else
            {
                targetAlpha = offAlpha;
            }

            currentAlpha[i] = Mathf.Lerp(
                currentAlpha[i],
                targetAlpha,
                fadeSpeed * Time.deltaTime
            );

            Color color = speedLights[i].color;
            color.a = currentAlpha[i];
            speedLights[i].color = color;
        }
    }

    private float GetSpeed()
    {
        return busController.GetCurrentSpeedKMH();
    }
}