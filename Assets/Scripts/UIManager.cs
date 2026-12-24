using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject hitUI;

    public GameObject deathUI;

    public TextMeshProUGUI ammoText;

    public Image healthBar;
    public Gradient healthGradient;

    private void Awake()
    {
        Time.timeScale = 1.0f;
        Instance = this;
    }

    public void InstantiateHitUI()
    {
        Instantiate(hitUI, transform);
    }

    public void RestartGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowEndScreen(GameObject panel)
    {
        if (Time.timeScale == 0) return;
        Time.timeScale = 0;
        panel.transform.SetAsLastSibling();
        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SetHealthValue(int health)
    {
        float floatHealth = (float) health / 100;
        healthBar.color = healthGradient.Evaluate(floatHealth);
        healthBar.fillAmount = floatHealth;
    }
}
