using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverScreen;
    public GameObject youWinText;
    public GameObject youLoseText;
    
    public EnemyController enemy;
    public PlayerController player;
    public GameObject gameMusic;

    private void Start()
    {
        gameOverScreen.SetActive(false);
        youWinText.SetActive(false);
        youLoseText.SetActive(false);
        gameMusic.SetActive(true);
    }

    private void Update()
    {
        if(!enemy.isAlive)
        {
            gameOverScreen.SetActive(true);
            youWinText.SetActive(true);
            youLoseText.SetActive(false);
        }
        else if (!player.isAlive)
        {
            gameOverScreen.SetActive(true);
            youWinText.SetActive(false);
            youLoseText.SetActive(true);
        }
        
    }

    public void RestartTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }
}
