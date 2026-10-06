using UnityEngine;

public class RealSteeringWheelSync : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusController3D busController;
    [SerializeField] private Transform realSteeringWheel;
    [SerializeField] private WheelCollider steeringWheelCollider;

    [Header("Steering Wheel")]
    [SerializeField] private float maxSteeringWheelRotation = 120f;

    [Header("Rotation Axis")]
    [SerializeField] private Axis rotationAxis = Axis.Y;
    [SerializeField] private bool invertRotation = false;

    public enum Axis
    {
        X,
        Y,
        Z
    }

    private Quaternion originalLocalRotation;

    private void Start()
    {
        if (realSteeringWheel != null)
        {
            originalLocalRotation = realSteeringWheel.localRotation;
        }
    }

    private void LateUpdate()
    {
        if (busController == null)
            return;

        if (realSteeringWheel == null)
            return;

        if (steeringWheelCollider == null)
            return;

        float steerAngle = steeringWheelCollider.steerAngle;

        float normalizedSteering =
            steerAngle / busController.maxSteerAngle;

        normalizedSteering = Mathf.Clamp(
            normalizedSteering,
            -1f,
            1f
        );

        if (invertRotation)
            normalizedSteering = -normalizedSteering;

        float rotation =
            normalizedSteering * maxSteeringWheelRotation;

        Quaternion steeringRotation;

        switch (rotationAxis)
        {
            case Axis.X:
                steeringRotation = Quaternion.Euler(rotation, 0f, 0f);
                break;

            case Axis.Y:
                steeringRotation = Quaternion.Euler(0f, rotation, 0f);
                break;

            default:
                steeringRotation = Quaternion.Euler(0f, 0f, rotation);
                break;
        }

        realSteeringWheel.localRotation =
            originalLocalRotation * steeringRotation;
    }
}