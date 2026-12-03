using UnityEngine;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    public Button playButton;

    void Awake()
    {
        if (playButton) playButton.onClick.AddListener(OnPlay);
    }

    void OnPlay()
    {
        RunState.Instance.ResetForNewRun();
        SceneFlow.LoadMap();
    }
}