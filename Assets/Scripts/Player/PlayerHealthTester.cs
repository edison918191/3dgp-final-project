
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerHealthTester : MonoBehaviour
{
    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // 按 H：扣除 20 HP
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            playerHealth.TakeDamage(20f);
        }

        // 按 J：恢復 20 HP
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            playerHealth.Heal(20f);
        }
    }
}
