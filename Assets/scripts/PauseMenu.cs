using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public Button resumeButton;
    public Button quitButton;

    void Awake()
    {
        gameObject.SetActive(false);
        if (resumeButton) resumeButton.onClick.AddListener(() => gameObject.SetActive(false));
        if (quitButton) quitButton.onClick.AddListener(QuitRun);
    }

    public void Open() => gameObject.SetActive(true);

    void QuitRun()
    {
        Time.timeScale = 1f;
        RunState.Instance.ResetForNewRun();
        SceneFlow.LoadStart();
    }
}