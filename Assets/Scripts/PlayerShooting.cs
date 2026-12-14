using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public Gun gun;
    public PlayerHealth playerHealth;
    public PauseMenu pauseMenu;
    private bool isHoldingShoot = false;

    void OnShoot()
    {
        isHoldingShoot = true;
    }

    void OnShootRelease()
    {
        isHoldingShoot = false;
    }

    void OnReload()
    {
        if (gun != null)
        {
            gun.TryReload();
        }
    }
   
    void Update()
    {
        if (playerHealth.isDead || pauseMenu.pauseGame)
        {
            return;
        } 
        if (isHoldingShoot && gun != null)
        {
            gun.Shoot();
        }
    }
}
