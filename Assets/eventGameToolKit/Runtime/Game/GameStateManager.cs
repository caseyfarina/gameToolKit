using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages game pause, victory states, and automatically coordinates with timers across the scene.
/// Common use: Pause menu systems, game over screens, victory conditions, or level completion handlers.
/// </summary>
[AddComponentMenu("EGTK/Starter/Game State Manager")]
[HelpURL("https://caseyfarina.github.io/egtk-docs/index.html#GameStateManager")]
public class GameStateManager : MonoBehaviour
{
    [Header("Quit Settings")]
    [Tooltip("Press Escape to quit the application. Ignored while a first-person controller or lockMouseCursorToDisplay uses Escape to free the cursor. Disable if you want to use Escape for something else (e.g. a pause menu).")]
    [SerializeField] private bool quitOnEscape = true;

    [Header("Pause Settings")]
    [Tooltip("Key that toggles pause. Uses the Input System Key list.")]
    [SerializeField] private Key pauseInputKey = Key.P;
    [SerializeField] private bool startPaused = false;
    [SerializeField] private bool autoPauseTimers = true;

    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject restartButton;

    [Header("Events")]
    /// <summary>
    /// Fires when the game is paused
    /// </summary>
    public UnityEvent onGamePaused;
    /// <summary>
    /// Fires when the game is resumed from pause
    /// </summary>
    public UnityEvent onGameResumed;
    /// <summary>
    /// Fires when the victory state is triggered
    /// </summary>
    public UnityEvent onVictory;
    /// <summary>
    /// Fires when the game over state is triggered (player loses/dies)
    /// </summary>
    public UnityEvent onGameOver;

    private bool isPaused = false;
    private bool hasWon = false;
    private bool isGameOver = false;
    private GameTimerManager[] timers;

    public bool IsPaused => isPaused;
    public bool IsPlaying => !isPaused && !hasWon && !isGameOver;
    public bool HasWon => hasWon;
    public bool IsGameOver => isGameOver;

    private void Start()
    {
        // Find all timer managers in the scene if auto-pause is enabled
        if (autoPauseTimers)
        {
            timers = FindObjectsByType<GameTimerManager>(FindObjectsSortMode.None);
            Debug.Log($"Found {timers.Length} timer manager(s) for auto-pause");
        }

        if (startPaused)
        {
            PauseGame();
        }
        else
        {
            UpdateUI();
        }
    }

    private void Update()
    {
        if (quitOnEscape && EGTKInput.WasKeyPressedThisFrame(Key.Escape))
        {
            if (EscapeFreesCursor())
                Debug.Log("[GameStateManager] Escape frees the mouse cursor in this scene, so it does not quit. Add InputQuitGame to quit with a key.", this);
            else
                Application.Quit();
        }

        if (EGTKInput.WasKeyPressedThisFrame(pauseInputKey))
            TogglePause();
    }

    // One Escape press must not both free the cursor and close the game.
    private static bool EscapeFreesCursor()
    {
        foreach (CharacterControllerFP fp in FindObjectsByType<CharacterControllerFP>(FindObjectsSortMode.None))
        {
            if (fp.isActiveAndEnabled && fp.CursorToggleKey == Key.Escape) return true;
        }

        lockMouseCursorToDisplay cursorLock = FindFirstObjectByType<lockMouseCursorToDisplay>();
        return cursorLock != null && cursorLock.isActiveAndEnabled;
    }

    /// <summary>
    /// Toggle pause state - can be called from UI buttons or other scripts
    /// </summary>
    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    /// <summary>
    /// Pause the game
    /// </summary>
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        // Auto-pause all timers if enabled
        if (autoPauseTimers && timers != null)
        {
            foreach (var timer in timers)
            {
                if (timer != null && timer.IsRunning)
                {
                    timer.PauseTimer(true); // External pause request
                }
            }
        }

        UpdateUI();
        onGamePaused.Invoke();
        Debug.Log("Game Paused");
    }

    /// <summary>
    /// Resume the game
    /// </summary>
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        // Auto-resume all paused timers if enabled
        if (autoPauseTimers && timers != null)
        {
            foreach (var timer in timers)
            {
                if (timer != null && timer.IsPaused)
                {
                    timer.ResumeTimer();
                }
            }
        }

        UpdateUI();
        onGameResumed.Invoke();
        Debug.Log("Game Resumed");
    }

    /// <summary>
    /// Restart the current scene
    /// </summary>
    public void RestartScene()
    {
        Time.timeScale = 1f; // Ensure scene can load
        GameData.SetIsRestart(true); // Managers with Persist Across Scenes follow their On Restart setting
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Trigger victory state
    /// </summary>
    public void Victory()
    {
        if (!hasWon && !isGameOver)
        {
            hasWon = true;
            Time.timeScale = 0f; // Pause the game on victory
            UpdateUI();
            onVictory.Invoke();
            Debug.Log("Victory!");
        }
    }

    /// <summary>
    /// Trigger game over state (player loses/dies)
    /// </summary>
    public void GameOver()
    {
        if (!isGameOver && !hasWon)
        {
            isGameOver = true;
            Time.timeScale = 0f; // Pause the game on game over
            UpdateUI();
            onGameOver.Invoke();
            Debug.Log("Game Over!");
        }
    }

    private void UpdateUI()
    {
        // Show/hide pause panel (only when paused, not victory or game over)
        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused && !hasWon && !isGameOver);
        }

        // Show/hide victory panel (only when won)
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(hasWon);
        }

        // Show/hide game over panel (only when game over)
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(isGameOver);
        }

        // Show/hide restart button (when paused OR when won OR when game over)
        if (restartButton != null)
        {
            restartButton.SetActive(isPaused || hasWon || isGameOver);
        }
    }
}