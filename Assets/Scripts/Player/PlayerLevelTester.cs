using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLevelTester : MonoBehaviour
{
    [SerializeField] private PlayerExperience playerExperience;

    private void Awake()
    {
        if (playerExperience == null)
            playerExperience = GetComponent<PlayerExperience>();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.lKey.wasPressedThisFrame)
        {
            playerExperience.AddXP(100);
        }
    }
}