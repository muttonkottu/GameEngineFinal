using System;
using UnityEngine;

public class BulletShooter : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;

    private float timer = 0;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > 0.3f)
        {
            timer = 0;
            ShootBullet();
        }
    }

    private void ShootBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
    }
}
