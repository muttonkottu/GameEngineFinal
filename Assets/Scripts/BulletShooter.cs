using System;
using UnityEngine;
using UnityEngine.Pool;

public class BulletShooter : MonoBehaviour
{
    [SerializeField] private Bullet bullet;
    private ObjectPool<Bullet> bulletPool;
    private float bulletSpeed = 5f;
    
    private void Awake()
    {
        bulletPool = new ObjectPool<Bullet>(
            createFunc: CreateBullet,
            actionOnGet: null,
            actionOnRelease: b => b.gameObject.SetActive(false),
            actionOnDestroy: b => Destroy(b.gameObject),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 50
        );
    }

    private Bullet CreateBullet()
    {
        Bullet newBullet = Instantiate(bullet);
        newBullet.gameObject.SetActive(false);
        newBullet.Init(bulletPool);
        return newBullet;
    }
    
    private float timer = 0;
    
    private void Update()
    {
        if (GameManager.Instance.waveEnded == true)
        {
            return;
        }
        timer += Time.deltaTime;
        if (timer > 0.3f)
        {
            timer = 0;
            Shoot();
        }
    }

    private void Shoot()
    {
        Bullet newBullet = bulletPool.Get();
        newBullet.Launch(transform.position, transform.up * bulletSpeed);
    }
}
