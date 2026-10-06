using UnityEngine;

public class BusControlSwitcher : MonoBehaviour
{
    [Header("Control Groups")]
    [SerializeField] private GameObject leftButton;
    [SerializeField] private GameObject rightButton;
    [SerializeField] private GameObject steering;

    private bool steeringMode = false;

    private void Start()
    {
        ApplyControlMode();
    }

    public void ToggleControls()
    {
        steeringMode = !steeringMode;

        ApplyControlMode();
        PauseManager.Instance.ResumeGame();
    }

    private void ApplyControlMode()
    {
        if (leftButton != null)
            leftButton.SetActive(!steeringMode);

        if (rightButton != null)
            rightButton.SetActive(!steeringMode);

        if (steering != null)
            steering.SetActive(steeringMode);
    }
}