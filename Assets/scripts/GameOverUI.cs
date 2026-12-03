using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text titleText;
    public Button actionButton;
    public TMP_Text actionLabel;

    bool victory;

    public void Show(bool win)
    {
        victory = win;
        gameObject.SetActive(true);

        if (actionButton)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OnAction);
        }

        if (titleText)
        {
            titleText.text = win ? "Victory" : "Game Over";
            titleText.color = win ? new Color(1f, 0.9f, 0.3f) : new Color(0.9f, 0.2f, 0.2f);
        }
        if (actionLabel)
            actionLabel.text = win ? "Continue" : "Return to Start";
    }

    void OnAction()
    {
        if (victory)
        {
            if (RunState.Instance != null)
            {
                RunState.Instance.currentMapNode++;
                Debug.Log($"<color=green>[VICTORY]</color> Node incremented to: {RunState.Instance.currentMapNode}");
            }
            SceneFlow.LoadReward();
        }
        else
        {
            if (RunState.Instance != null) RunState.Instance.ResetForNewRun();
            SceneFlow.LoadStart();
        }
    }
}