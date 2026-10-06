using UnityEngine;
using UnityEngine.UI;

public class AnalogSpeedometer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusController3D busController;
    [SerializeField] private RectTransform needle;

    [Header("Speed Settings")]
    [SerializeField] private float maxSpeed = 215f;

    [Header("Needle Rotation")]
    [SerializeField] private float minAngle = -120f;
    [SerializeField] private float maxAngle = 240f;

    [Header("Smoothness")]
    [SerializeField] private float smoothSpeed = 8f;

    private float currentAngle;

    private void Update()
    {
        if (busController == null || needle == null)
            return;

        float speed = busController.GetSpeedKMH();

        speed = Mathf.Clamp(speed, 0f, maxSpeed);

        float targetAngle = Mathf.Lerp(
            minAngle,
            maxAngle,
            speed / maxSpeed
        );

        currentAngle = Mathf.Lerp(
            currentAngle,
            targetAngle,
            smoothSpeed * Time.deltaTime
        );

        needle.localRotation = Quaternion.Euler(
            0f,
            0f,
            -currentAngle
        );
    }
}