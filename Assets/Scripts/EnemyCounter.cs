using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounter : MonoBehaviour
{
    public GameObject victoryPanel;
    public int enemiesCount;
    private EnemyCounter enemyCounter;
    public int sceneIndex = 0;

    void Start()
    {
        enemyCounter = FindObjectOfType<EnemyCounter>();
        sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex == 1)
        {
            enemiesCount = 4;
        }
        else if (sceneIndex == 2)
        {
            enemiesCount = 6;
        }
    }
    
    public void EnemyKilled()
    {
        enemiesCount--;

        if (enemiesCount <= 0)
        {
            victoryPanel.SetActive(true);
            FindObjectOfType<PlayerShooting>().canShoot = false;
            PlayerLook.Instance.canLook = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    
    public void NextLevel()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(++sceneIndex);
    }
}