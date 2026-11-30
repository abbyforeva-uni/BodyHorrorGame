using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text titleText;
    public Button restartButton;

    void Awake()
    {
        restartButton.onClick.AddListener(Restart);
        gameObject.SetActive(false);
    }

    public void Show(bool victory)
    {
        gameObject.SetActive(true);
        titleText.text = victory ? "Victory" : "Game Over";
        titleText.color = victory ? new Color(1f, 0.9f, 0.3f) : new Color(0.9f, 0.2f, 0.2f);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}