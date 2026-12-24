using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public Gun gun;
    private bool isHoldingShoot;

    void OnShoot() => isHoldingShoot = true;
    void OnShootRelease() => isHoldingShoot = false;

    void OnReload()
    {
        if (Time.timeScale > 0) gun.TryReload();
    }

    void Update()
    {
        if (Time.timeScale > 0 && isHoldingShoot) gun.Shoot();
    }
}
