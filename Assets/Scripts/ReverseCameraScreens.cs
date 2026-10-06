using UnityEngine;

public class ReverseCameraScreens : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BusController3D busController;
    [SerializeField] private BusCameraController cameraController;

    [Header("Reverse Screens")]
    [SerializeField] private GameObject leftScreen;
    [SerializeField] private GameObject rearScreen;
    [SerializeField] private GameObject rightScreen;

    private void Update()
    {
        if (busController == null || cameraController == null)
            return;

        bool isReverse =
            busController.currentGear == BusController3D.Gear.Reverse;

        bool isInterior =
            cameraController.IsInteriorCamera();

        bool showScreens = isReverse && isInterior;

        if (leftScreen != null)
            leftScreen.SetActive(showScreens);

        if (rearScreen != null)
            rearScreen.SetActive(showScreens);

        if (rightScreen != null)
            rightScreen.SetActive(showScreens);
    }
}