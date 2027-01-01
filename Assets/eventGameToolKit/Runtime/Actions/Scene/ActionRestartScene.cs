using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Reloads the current scene, resetting all game state to initial conditions.
/// Common use: Retry buttons after game over, level restart functionality, or debugging/testing tools.
/// </summary>
[AddComponentMenu("EGTK/Starter/Action Restart Scene")]
[HelpURL("https://caseyfarina.github.io/egtk-docs/index.html#ActionRestartScene")]
public class ActionRestartScene : MonoBehaviour
{
    /// <summary>
    /// Restart the current scene - call this from UnityEvents or UI buttons
    /// </summary>
    public void RestartScene()
    {
        Time.timeScale = 1f; // Ensure scene can load properly
        GameData.SetIsRestart(true); // Managers with Persist Across Scenes follow their On Restart setting
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}