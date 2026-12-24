using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public AudioClip hitSFX;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Damage")) return;
        DecreaseHealth(10);
    }

    private void DecreaseHealth(int amount)
    {
        health -= amount;
        UIManager.Instance.SetHealthValue(health);
        AudioManager.Instance.PlaySFX(hitSFX);
        PlayerLook.Instance.addShake(0.1f, 0.25f);
        UIManager.Instance.InstantiateHitUI();
        if (health == 0)
        {
            UIManager.Instance.ShowEndScreen(UIManager.Instance.deathUI);
            return;
        }
    }

    private void Die()
    {
        Time.timeScale = 0f;
    }
}
