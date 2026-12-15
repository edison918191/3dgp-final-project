using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerTeleport : MonoBehaviour
{
    [SerializeField] private ParticleSystem particleSystem;
    [SerializeField] private AudioSource teleportSound;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void DoTeleport(Vector3 location, bool emitParticle = true, bool playAudio = true)
    {
        controller.enabled = false;
        transform.position = location;

        if (emitParticle)
        {
            if (particleSystem) particleSystem.Play();
        }

        if (playAudio)
        {
            if (teleportSound) teleportSound.Play();
        }

        controller.enabled = true;
    }
}
