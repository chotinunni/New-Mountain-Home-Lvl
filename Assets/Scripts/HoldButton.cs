// using UnityEngine;
// using UnityEngine.Events;
// using UnityEngine.EventSystems;

// public class UIHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
// {
//     [Header("Continuous Execution Events")]
//     [Tooltip("This fires EVERY FRAME while you hold down the button.")]
//     public UnityEvent onButtonHeld;

//     [Tooltip("This fires ONCE when you release your finger/mouse.")]
//     public UnityEvent onButtonReleased;

//     private bool _isPressed = false;

//     private void Update()
//     {
//         // Keep triggering the holding event every frame
//         if (_isPressed && onButtonHeld != null)
//         {
//             onButtonHeld.Invoke();
//         }
//     }

//     public void OnPointerDown(PointerEventData eventData)
//     {
//         _isPressed = true;
//     }

//     public void OnPointerUp(PointerEventData eventData)
//     {
//         ResetButton();
//     }

//     public void OnPointerExit(PointerEventData eventData)
//     {
//         // Safely stops the bus if the player slips their finger off the button graphics area
//         ResetButton();
//     }

//     private void OnDisable()
//     {
//         ResetButton();
//     }

//     private void ResetButton()
//     {
//         if (_isPressed)
//         {
//             _isPressed = false;
//             if (onButtonReleased != null)
//             {
//                 onButtonReleased.Invoke();
//             }
//         }
//     }
// }
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UIHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Continuous Execution Events")]
    [Tooltip("This fires EVERY FRAME while you hold down the button.")]
    public UnityEvent onButtonHeld;

    [Tooltip("This fires ONCE when you release your finger/mouse.")]
    public UnityEvent onButtonReleased;

    [Header("Click Animation Settings")]
    [Tooltip("How much the button scales down when pressed (e.g., 0.9 = 90% size).")]
    [SerializeField] private Vector3 _pressedScale = new Vector3(0.9f, 0.9f, 0.9f);
    
    [Tooltip("How much the button moves down vertically when pressed (UI units).")]
    [SerializeField] private float _pressedVerticalDip = -10f;
    
    [Tooltip("How fast the button animates down and up.")]
    [SerializeField] private float _animationSpeed = 15f;

    private bool _isPressed = false;
    private RectTransform _rectTransform;
    
    // Store original values to snap back to perfectly
    private Vector3 _originalScale;
    private Vector3 _originalAnchoredPosition;
    
    // Smooth target trackers
    private Vector3 _targetScale;
    private Vector3 _targetAnchoredPosition;

    private void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
        if (_rectTransform != null)
        {
            _originalScale = _rectTransform.localScale;
            _originalAnchoredPosition = _rectTransform.anchoredPosition;
            
            // Initial targets match resting state
            _targetScale = _originalScale;
            _targetAnchoredPosition = _originalAnchoredPosition;
        }
    }

    private void Update()
    {
        // 1. Core Logic: Keep triggering the holding event every frame
        if (_isPressed && onButtonHeld != null)
        {
            onButtonHeld.Invoke();
        }

        // 2. Animation Logic: Smoothly interpolate size and position towards targets
        if (_rectTransform != null)
        {
            _rectTransform.localScale = Vector3.Lerp(_rectTransform.localScale, _targetScale, _animationSpeed * Time.deltaTime);
            _rectTransform.anchoredPosition = Vector3.Lerp(_rectTransform.anchoredPosition, _targetAnchoredPosition, _animationSpeed * Time.deltaTime);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isPressed = true;
        
        // Set visual targets to the "pressed/down" state
        _targetScale = Vector3.Scale(_originalScale, _pressedScale);
        _targetAnchoredPosition = _originalAnchoredPosition + new Vector3(0f, _pressedVerticalDip, 0f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetButton();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetButton();
    }

    private void OnDisable()
    {
        ResetButton();
    }

    private void ResetButton()
    {
        if (_isPressed)
        {
            _isPressed = false;
            
            // Snap visual targets back to original resting values
            _targetScale = _originalScale;
            _targetAnchoredPosition = _originalAnchoredPosition;

            if (onButtonReleased != null)
            {
                onButtonReleased.Invoke();
            }
        }
    }
}
