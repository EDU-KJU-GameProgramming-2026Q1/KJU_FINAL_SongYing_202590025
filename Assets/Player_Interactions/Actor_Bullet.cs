using UnityEngine;

public class Actor_Bullet : MonoBehaviour
{
    public GameObject MissEffect, HitEffect, ShootEffect;
    public AudioClip ShootSound, HitSound;
    public AudioSource audioSource;


    public float BulletDestroyDelay = 0.2f;
    private float bulletDamage = 5f;
    private bool isHit = false;

    private Rigidbody rb;
    private Vector3 lastVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (audioSource != null && ShootSound != null)
            audioSource.PlayOneShot(ShootSound);

        ShowEffectSafe(ShootEffect);
    }

    void FixedUpdate()
    {
        if (rb != null && rb.velocity.sqrMagnitude > 0.1f)
            lastVelocity = rb.velocity;
    }

    public void SetDamage(float amount)
    {
        bulletDamage = amount;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isHit) return;
        HandleHit(collision.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isHit) return;
        HandleHit(other.gameObject);
    }

    void HandleHit(GameObject hitObject)
    {
        Debug.Log("Bullet hit: " + hitObject.name + " / Tag: " + hitObject.tag);

        PlayerHealth player = hitObject.GetComponentInParent<PlayerHealth>();
        EnemyHealth enemy = hitObject.GetComponentInParent<EnemyHealth>();

        if (player != null)
        {
            isHit = true;
            player.TakeDamage(bulletDamage);
            ShowEffectSafe(HitEffect, 0.01f);
            PlayHitSound();
            Destroy(gameObject, BulletDestroyDelay);
            return;
        }

        if (enemy != null)
        {
            isHit = true;
            enemy.TakeDamage(bulletDamage);
            ShowEffectSafe(HitEffect, 0.01f);
            PlayHitSound();
            Destroy(gameObject, BulletDestroyDelay);
            return;
        }

        isHit = true;
        ShowEffectSafe(MissEffect, 0.01f);
        PlayHitSound();
        Destroy(gameObject, BulletDestroyDelay);
    }

    void PlayHitSound()
    {
        if (HitSound != null)
            AudioSource.PlayClipAtPoint(HitSound, transform.position);
    }

    void ShowEffectSafe(GameObject effect, float calibTime)
    {
        if (effect == null) return;

        Vector3 bulletSpeed = lastVelocity;

        if (bulletSpeed.sqrMagnitude < 0.001f && rb != null)
            bulletSpeed = rb.velocity;

        Vector3 pos = transform.position;
        Quaternion dir = transform.rotation;

        if (bulletSpeed.sqrMagnitude > 0.001f)
        {
            pos = transform.position - (bulletSpeed * calibTime);
            dir = Quaternion.LookRotation(bulletSpeed.normalized);
        }

        GameObject clone = Instantiate(effect, pos, dir);
        Destroy(clone, 2f);
    }

    void ShowEffectSafe(GameObject effect)
    {
        if (effect == null) return;

        GameObject clone = Instantiate(effect, transform.position, transform.rotation);
        Destroy(clone, 2f);
    }
}