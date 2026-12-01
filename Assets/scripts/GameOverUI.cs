using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text titleText;
    public Button restartButton;

    public void Show(bool victory)
    {
        gameObject.SetActive(true);

        if (titleText == null) titleText = GetComponentInChildren<TMP_Text>();
        if (restartButton == null) restartButton = GetComponentInChildren<Button>();

        if (restartButton)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(Restart);
        }

        if (titleText)
        {
            titleText.text = victory ? "Victory" : "Game Over";
            titleText.color = victory
                ? new Color(1f, 0.9f, 0.3f)
                : new Color(0.9f, 0.2f, 0.2f);
        }
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}