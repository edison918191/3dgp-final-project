
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Light))]
[RequireComponent(typeof(AudioSource))]
public class LightningEffect : MonoBehaviour
{
    [Header("Lightning Interval")]
    [SerializeField] private float minInterval = 5f;
    [SerializeField] private float maxInterval = 15f;

    [Header("Lightning Settings")]
    [SerializeField] private float flashIntensity = 3f;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Thunder Settings")]
    [SerializeField] private AudioClip thunderClip;
    [SerializeField] private float minThunderDelay = 0.5f;
    [SerializeField] private float maxThunderDelay = 2f;
    [SerializeField] private float thunderVolume = 0.8f;

    private Light lightningLight;
    private AudioSource audioSource;

    private void Awake()
    {
        lightningLight = GetComponent<Light>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        lightningLight.intensity = 0f;
        StartCoroutine(LightningRoutine());
    }

    private IEnumerator LightningRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(minInterval, maxInterval));

            StartCoroutine(PlayThunder());

            int flashCount = Random.Range(1, 4);

            for (int i = 0; i < flashCount; i++)
            {
                lightningLight.intensity =
                    Random.Range(
                        flashIntensity * 0.5f,
                        flashIntensity);

                yield return new WaitForSeconds(flashDuration);

                lightningLight.intensity = 0f;

                yield return new WaitForSeconds(
                    Random.Range(0.08f, 0.2f));
            }
        }
    }

    private IEnumerator PlayThunder()
    {
        yield return new WaitForSeconds(
            Random.Range(minThunderDelay, maxThunderDelay));

        if (thunderClip != null)
        {
            audioSource.pitch = Random.Range(0.85f, 1.05f);
            audioSource.PlayOneShot(thunderClip, thunderVolume);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (lightningLight != null)
            lightningLight.intensity = 0f;

        if (audioSource != null)
            audioSource.Stop();
    }
}
