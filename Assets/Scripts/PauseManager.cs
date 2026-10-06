using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    // 1. Create a static reference to this specific instance
    public static PauseManager Instance { get; private set; }

    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private KeyCode PauseKey = KeyCode.P;

    private bool isPaused = false;

    private void Awake()
    {
        // 2. Initialize the Singleton instance when the game boots
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    // FIX: Uncommented Update so Unity checks for inputs every frame
    private void Update()
    {
        HandleKeyboardPause();
    }

    private void HandleKeyboardPause()
    {
        // FIX: Removed GetKeyUp. Now it only toggles once per tap of the 'P' key.
        if (Input.GetKeyDown(PauseKey))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    // 3. Removed 'static' here so it can interact with the pausePanel UI
    public void ResumeGame()
    {
        isPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void Home()
    {
        Time.timeScale = 1f;

        // Change this later to your actual Home scene name/index.
        SceneManager.LoadScene(0);
    }
}
