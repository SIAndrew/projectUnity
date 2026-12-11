using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void Exitgame()
    {
        Debug.Log("Вы вышли из игры");
        Application.Quit();
    }
}
