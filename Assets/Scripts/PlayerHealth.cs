using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;

    public AudioClip hitSFX;

    public bool isDead = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            DecreaseHealth(10);
        }
    }

    private void DecreaseHealth(int decreaseAmount)
    {
        health -= decreaseAmount;
        PlayerLook.Instance.addShake(0.1f, 0.25f);
        UIManager.Instance.InstantiateHitUI();
        AudioManager.Instance.PlaySFX(hitSFX);
        UIManager.Instance.SetHealthValue(health);

        if (health <= 0){
            Die();
        }
    }

    private void Die(){
        isDead = true;
        Time.timeScale = 0f;
        UIManager.Instance.EnableDeathUI();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
