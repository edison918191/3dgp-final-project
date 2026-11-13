
using UnityEngine;
using System.Collections.Generic;

public class ExplosiveBarrel : MonoBehaviour, IDamageable
{
    [Header("Barrel Settings")]
    [SerializeField] private float maxHealth = 30f;
    private float currentHealth;
    private bool hasExploded;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionDamage = 50f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private LayerMask damageLayers = ~0;

    [Header("Effects")]
    [SerializeField] private ParticleSystem explosionEffect;
    [SerializeField] private AudioClip explosionSound;

    private GameObject lastAttacker;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (hasExploded || damage <= 0f)
            return;

        currentHealth -= damage;

        if (attacker != null)
            lastAttacker = attacker;

        Debug.Log($"Barrel HP: {currentHealth}");

        if (currentHealth <= 0f)
            Explode();
    }

    private void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        Debug.Log("Barrel Exploded!");

        // 爆炸特效
        if (explosionEffect != null)
        {
            ParticleSystem effect = Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            effect.Play();

            Destroy(effect.gameObject, 5f);
        }

        
        // 爆炸音效（2D）
        if (explosionSound != null)
        {
            GameObject soundObject = new GameObject("ExplosionSound");

            AudioSource source = soundObject.AddComponent<AudioSource>();

            source.clip = explosionSound;
            source.volume = 1f;
            source.spatialBlend = 0f; // 2D 音效
            source.playOnAwake = false;

            source.Play();

            Destroy(soundObject, explosionSound.length + 0.1f);

            Debug.Log("Explosion Sound Played!");
        }
        else
        {
            Debug.LogWarning("Explosion Sound is not assigned!");
        }


        // 搜尋爆炸範圍內的 Collider
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            explosionRadius,
            damageLayers,
            QueryTriggerInteraction.Collide
        );

        // 避免同一個目標有多個 Collider 而重複受傷
        HashSet<IDamageable> damagedTargets =
            new HashSet<IDamageable>();

        foreach (Collider hit in hits)
        {
            IDamageable target =
                hit.GetComponentInParent<IDamageable>();

            if (target == null)
                continue;

            // 不傷害自己
            if (target == (IDamageable)this)
                continue;

            // 避免同一目標重複受傷
            if (!damagedTargets.Add(target))
                continue;

            // 保留原本攻擊者，讓爆炸擊殺可以獲得獎勵
            GameObject attacker =
                lastAttacker != null ? lastAttacker : gameObject;

            target.TakeDamage(explosionDamage, attacker);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
