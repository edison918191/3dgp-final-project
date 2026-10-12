using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponInput : MonoBehaviour
{
    private WeaponManager weaponManager;
    private PlayerHealth playerHealth;

    private PlayerInput playerInput;
    private InputAction fireAction;

    private void Awake()
    {
        weaponManager = GetComponent<WeaponManager>();
        playerHealth = GetComponent<PlayerHealth>();
        playerInput = GetComponent<PlayerInput>();

        if (weaponManager == null)
        {
            Debug.LogError("Player 沒有掛 WeaponManager！");
        }

        if (playerInput == null)
        {
            Debug.LogError("Player 沒有掛 PlayerInput！");
            return;
        }

        fireAction = playerInput.actions.FindAction("Fire");

        if (fireAction == null)
        {
            Debug.LogError("找不到 Fire Input Action！");
        }
    }

    private void Update()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (weaponManager == null || fireAction == null)
            return;

        WeaponBase currentWeapon = weaponManager.CurrentWeapon;

        if (currentWeapon == null)
            return;

        // 全自動武器：只有按住左鍵才持續射擊
        if (currentWeapon.FireMode == FireMode.FullAuto &&
            fireAction.IsPressed())
        {
            weaponManager.Fire();
        }
    }

    public void OnFire(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (weaponManager == null)
            return;

        WeaponBase currentWeapon = weaponManager.CurrentWeapon;

        if (currentWeapon == null)
            return;

        // 半自動武器：按下一次射擊一次
        if (currentWeapon.FireMode == FireMode.SemiAuto)
        {
            weaponManager.Fire();
        }
    }

    public void OnReload(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        weaponManager?.Reload();
    }

    public void OnSwitchWeapon(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        weaponManager?.SwitchWeapon();
    }
}