using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public AudioClip hitSFX;

    void OnCollisionEnter(Collision collision)
    {
        if (Time.timeScale == 0 || !collision.gameObject.CompareTag("Damage")) return;
        DecreaseHealth(10);
    }

    void DecreaseHealth(int amount)
    {
        health = Mathf.Max(0, health - amount);
        UIManager.Instance.SetHealthValue(health);
        AudioManager.Instance.PlaySFX(hitSFX);
        if (health == 0)
        {
            UIManager.Instance.ShowEndScreen(UIManager.Instance.deathUI);
            return;
        }
        PlayerLook.Instance.addShake(0.1f, 0.25f);
        UIManager.Instance.InstantiateHitUI();
    }
}
