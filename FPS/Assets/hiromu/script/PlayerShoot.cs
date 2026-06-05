using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;   // ’e‚ÌPrefab
    public Transform firePoint;        // ”­ËˆÊ’u
    public float fireCooldown = 0.2f;

    float lastFireTime;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time > lastFireTime)
        {
            Shoot();
            lastFireTime = Time.time + fireCooldown;
        }
    }

    void Shoot()
    {
        Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation   // © ”­Ë‚ÌŒü‚«
        );
    }
}
