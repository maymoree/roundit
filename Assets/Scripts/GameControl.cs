using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    [Header("References")]
    public Transform ball;
    public GameObject gameOverUI; // parent object (text + button)

    [Header("Settings")]
    public float deathY = -10f; // adjust based on your level

    private bool isGameOver = false;

    void Update()
    {
        if (isGameOver || ball == null) return;

        if (ball.position.y < deathY)
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        isGameOver = true;

        Debug.Log("Game Over");

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        Time.timeScale = 0f; // pause the game
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // unpause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}