using UnityEngine;

public class Actor_Rifle_SemiAuto : InterfaceBase_IItem
{
    [Header("Shoot Options")]
    public Transform FirePoint;
    public GameObject Bullet;
    public float BulletSpeed = 100f;
    public float BulletDamage = 5f;

    [Header("Fire Rate")]
    public float FireDelay = 0.2f;

    private float lastFireTime = 0f;

    // 鼠标点击一次调用一次
    public override void OnUse()
    {
        if (Time.time < lastFireTime + FireDelay)
            return;

        Fire();
        lastFireTime = Time.time;
    }

    void Fire()
    {
        if (Bullet == null || FirePoint == null)
        {
            Debug.LogError("Bullet 或 FirePoint 没有设置！");
            return;
        }

        Vector3 pos = FirePoint.position;
        Quaternion dir = FirePoint.rotation;

        GameObject bulletClone = Instantiate(Bullet, pos, dir);

        Actor_Bullet bulletScript = bulletClone.GetComponent<Actor_Bullet>();
        if (bulletScript != null)
        {
            bulletScript.SetDamage(BulletDamage);
        }

        Rigidbody rb = bulletClone.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(FirePoint.forward * BulletSpeed,
                ForceMode.VelocityChange);
        }

        Destroy(bulletClone, 2f);
    }

    public override void OnStopUse()
    {
        // 半自动模式不用处理
    }
}