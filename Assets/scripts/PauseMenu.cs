using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel;
    public Button openPauseButton; // The button on screen to open it
    public Button resumeButton;    // The button inside the panel to close it
    public Button quitButton;      // The button inside the panel to quit

    void Awake()
    {
        // Wire up the buttons
        if (openPauseButton) openPauseButton.onClick.AddListener(Open);
        if (resumeButton) resumeButton.onClick.AddListener(Close);
        if (quitButton) quitButton.onClick.AddListener(QuitRun);

        // Ensure the panel is closed at the start
        if (pausePanel) pausePanel.SetActive(false);
    }

    public void Open()
    {
        if (pausePanel) pausePanel.SetActive(true);
    }

    public void Close()
    {
        if (pausePanel) pausePanel.SetActive(false);
    }

    void QuitRun()
    {
        // Reset the run and go back to start
        if (RunState.Instance != null) RunState.Instance.ResetForNewRun();
        SceneFlow.LoadStart();
    }
}