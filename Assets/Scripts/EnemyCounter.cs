using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounter : MonoBehaviour
{
    public GameObject victoryPanel;
    private int remaining;

    public void RegisterEnemy()
    {
        remaining++;
    }

    public void EnemyKilled()
    {
        remaining--;
        if (remaining == 0)
            UIManager.Instance.ShowEndScreen(victoryPanel);
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
