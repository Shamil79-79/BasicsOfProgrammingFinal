using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject inGamePanel;
    public GameObject winPanel;
    public GameObject losePanel;

    public float panelDelay = 1.5f;
    private bool matchEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (inGamePanel != null) inGamePanel.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void GameOver(bool playerWon)
    {
        if (matchEnded) return;
        matchEnded = true;

        if (playerWon)
        {
            Invoke("OpenWinPanel", panelDelay);
        }
        else
        {
            Invoke("OpenLosePanel", panelDelay);
        }
    }

    private void OpenWinPanel()
    {
        if (inGamePanel != null) inGamePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);
    }

    private void OpenLosePanel()
    {
        if (inGamePanel != null) inGamePanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
}
