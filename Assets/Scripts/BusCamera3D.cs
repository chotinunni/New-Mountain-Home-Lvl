using UnityEngine;

public class BusCameraController : MonoBehaviour
{
    public enum CameraView
    {
        External,
        Interior,
        InteriorBackCam
    }

    [Header("References")]
    [SerializeField] private BusController3D busController;
    [SerializeField] private GameObject externalCamera;
    [SerializeField] private GameObject interiorCamera;
    [SerializeField] private GameObject interiorBackCamera;

    [Header("Drive External Camera")]
    [SerializeField] private Vector3 driveOffset = new Vector3(-1.2f, 10f, -20f);
    [SerializeField] private float driveLookHeight = 1.5f;

    [Header("Reverse External Camera")]
    [SerializeField] private Vector3 reverseOffset = new Vector3(-2f, 10f, 20f);
    [SerializeField] private float reverseLookHeight = 1.5f;

    [Header("External Camera Smoothness")]
    [SerializeField] private float positionSmooth = 5f;
    [SerializeField] private float rotationSmooth = 5f;

    [Header("Current Camera")]
    public CameraView currentCameraView = CameraView.External;

    private BusController3D.Gear previousGear;

    private void Start()
    {
        if (busController == null)
            busController = GetComponent<BusController3D>();

        if (busController == null)
        {
            Debug.LogError("BusController3D not found.");
            enabled = false;
            return;
        }

        previousGear = busController.currentGear;

        SetCamera(CameraView.External);
    }

    private void Update()
    {
        if (busController == null)
            return;

        if (busController.currentGear != previousGear)
        {
            previousGear = busController.currentGear;

            // IMPORTANT:
            // Do NOT change the current camera when gear changes.
            //
            // External stays External.
            // Interior stays Interior.
            // InteriorBackCam stays InteriorBackCam.
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            HandleCButton();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            HandleFButton();
        }
    }

    private void LateUpdate()
    {
        if (busController == null)
            return;

        if (currentCameraView == CameraView.External)
        {
            FollowExternalCamera();
        }
    }

    private void HandleCButton()
    {
        if (busController.currentGear == BusController3D.Gear.Drive)
        {
            // DRIVE:
            // External <-> Interior

            if (currentCameraView == CameraView.External)
            {
                SetCamera(CameraView.Interior);
            }
            else
            {
                SetCamera(CameraView.External);
            }
        }
        else
        {
            // REVERSE:
            // External <-> InteriorBack

            if (currentCameraView == CameraView.External)
            {
                SetCamera(CameraView.InteriorBackCam);
            }
            else
            {
                SetCamera(CameraView.External);
            }
        }
    }

    private void HandleFButton()
    {
        if (busController.currentGear == BusController3D.Gear.Drive)
        {
            // DRIVE:
            // External -> Interior
            // Interior -> InteriorBack
            // InteriorBack -> Interior

            if (currentCameraView == CameraView.External)
            {
                SetCamera(CameraView.Interior);
            }
            else if (currentCameraView == CameraView.Interior)
            {
                SetCamera(CameraView.InteriorBackCam);
            }
            else
            {
                SetCamera(CameraView.Interior);
            }
        }
        else
        {
            // REVERSE:
            // External -> InteriorBack
            // InteriorBack -> Interior
            // Interior -> InteriorBack

            if (currentCameraView == CameraView.External)
            {
                SetCamera(CameraView.InteriorBackCam);
            }
            else if (currentCameraView == CameraView.InteriorBackCam)
            {
                SetCamera(CameraView.Interior);
            }
            else
            {
                SetCamera(CameraView.InteriorBackCam);
            }
        }
    }

    private void SetCamera(CameraView newView)
    {
        currentCameraView = newView;

        if (externalCamera != null)
            externalCamera.SetActive(newView == CameraView.External);

        if (interiorCamera != null)
            interiorCamera.SetActive(newView == CameraView.Interior);

        if (interiorBackCamera != null)
            interiorBackCamera.SetActive(newView == CameraView.InteriorBackCam);
    }

    private void FollowExternalCamera()
    {
        if (externalCamera == null)
            return;

        Transform busTransform = busController.transform;
        Transform cameraTransform = externalCamera.transform;

        Vector3 localOffset;
        float lookHeight;

        if (busController.currentGear == BusController3D.Gear.Reverse)
        {
            localOffset = reverseOffset;
            lookHeight = reverseLookHeight;
        }
        else
        {
            localOffset = driveOffset;
            lookHeight = driveLookHeight;
        }

        Vector3 desiredPosition =
            busTransform.TransformPoint(localOffset);

        Vector3 lookTarget =
            busTransform.position +
            Vector3.up * lookHeight;

        Quaternion desiredRotation =
            Quaternion.LookRotation(
                lookTarget - desiredPosition,
                Vector3.up
            );

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPosition,
            positionSmooth * Time.deltaTime
        );

        cameraTransform.rotation = Quaternion.Slerp(
            cameraTransform.rotation,
            desiredRotation,
            rotationSmooth * Time.deltaTime
        );
    }

    public void ToggleCameraView()
    {
        HandleCButton();
    }

    public void ToggleBackCameraView()
    {
        HandleFButton();
    }

    // Used by ReverseCameraScreens
    public bool IsInteriorCamera()
    {
        return currentCameraView == CameraView.Interior;
    }

    public bool IsExternalCamera()
    {
        return currentCameraView == CameraView.External;
    }

    public CameraView GetCurrentCameraView()
    {
        return currentCameraView;
    }
}