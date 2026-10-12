using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerExperience))]
public class PlayerExperienceTester : MonoBehaviour
{
    private PlayerExperience playerExperience;

    private void Awake()
    {
        playerExperience = GetComponent<PlayerExperience>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // K：獲得 50 XP
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            playerExperience.AddXP(50);
        }

        // L：獲得 300 XP
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            playerExperience.AddXP(300);
        }
    }
}
