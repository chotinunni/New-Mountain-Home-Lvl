using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Element to Move")]
    [SerializeField] private RectTransform uiElement;

    [Header("Positions (Anchored Coordinates)")]
    [Tooltip("The position the button will move to when C is pressed.")]
    [SerializeField] private Vector2 targetPosition = new Vector2(200f, 150f);

    [Header("UI activeBackUI to Show/Hide")]
    [Tooltip("Drag the UI panel, button, or layout element here.")]
    [SerializeField] private GameObject activeBackUI;

    [Header("Starting State")]
    [Tooltip("Should this UI element start visible or hidden when the scene loads?")]
    [SerializeField] private bool startActive = true;

    private Vector2 _originalPosition;
    private bool _isAtTarget = false;

    void Start()
    {
        // 1. Force the UI background active on game start
        if (activeBackUI != null)
        {
            activeBackUI.SetActive(startActive);
        }
        else
        {
            Debug.LogWarning("UIManager: Please assign 'activeBackUI' in the Inspector!", this);
        }

        // 2. Cache the exact starting position set in the Unity Inspector layout
        if (uiElement != null)
        {
            _originalPosition = uiElement.anchoredPosition;
        }
        else
        {
            Debug.LogWarning("UIManager: Please assign a UI Element RectTransform in the Inspector!", this);
        }
    }

    void Update()
    {
        // Detect when the C key is clicked down once
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleLayoutProfile();
        }
    }

    /// <summary>
    /// Combined function to handle moving the element and hiding the background together
    /// </summary>
    public void ToggleLayoutProfile()
    {
        TogglePosition();
        ToggleVisibility();
    }

    public void ToggleVisibility()
    {
        if (activeBackUI == null) return;

        // Reads the current state and flips it (!true becomes false, !false becomes true)
        bool nextState = !activeBackUI.activeSelf;
        activeBackUI.SetActive(nextState);
    }

    public void TogglePosition()
    {
        if (uiElement == null) return;

        if (!_isAtTarget)
        {
            // Move to the new custom layout position
            uiElement.anchoredPosition = targetPosition;
            _isAtTarget = true;
        }
        else
        {
            // Reset precisely back to its starting layout point
            uiElement.anchoredPosition = _originalPosition;
            _isAtTarget = false;
        }
    }
}
