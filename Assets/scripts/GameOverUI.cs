using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text titleText;
    public Button actionButton;
    public TMP_Text actionLabel;

    bool victory;
    bool isBossFight;

    public void Show(bool win, bool isBoss)
    {
        victory = win;
        isBossFight = isBoss;
        gameObject.SetActive(true);

        if (actionButton)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OnAction);
        }

        if (titleText)
        {
            if (win && isBoss)
            {
                titleText.text = "Run Complete!";
                titleText.color = new Color(1f, 0.9f, 0.3f); // Gold
            }
            else if (win)
            {
                titleText.text = "Victory";
                titleText.color = new Color(1f, 0.9f, 0.3f); // Gold
            }
            else
            {
                titleText.text = "Game Over";
                titleText.color = new Color(0.9f, 0.2f, 0.2f); // Red
            }
        }

        if (actionLabel)
        {
            if (win && !isBoss)
                actionLabel.text = "Continue"; // Go to Reward Screen
            else
                actionLabel.text = "Return to Start"; // Go to Start Screen
        }
    }

    void OnAction()
    {
        if (victory && !isBossFight)
        {
            // Normal enemy defeated
            if (RunState.Instance != null)
            {
                RunState.Instance.currentMapNode++;
                RunState.Instance.nodesCompleted++;
            }
            SceneFlow.LoadReward();
        }
        else
        {
            // Boss defeated OR Player died
            if (RunState.Instance != null) RunState.Instance.ResetForNewRun();
            SceneFlow.LoadStart();
        }
    }
}