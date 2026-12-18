using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private Rigidbody2D rb;

    private IObjectPool<Bullet> bulletPool;
    
    private float releaseTime;
    private bool released = true;

    public void Init(IObjectPool<Bullet> pool)
    {
        bulletPool = pool;
    }
    
    public void Launch(Vector3 position, Vector3 velocity)
    {
        transform.localPosition = position;
        gameObject.SetActive(true);
        
        released = false;
        releaseTime = Time.time + lifeTime;

        rb.linearVelocity = velocity;
    }

    private void Update()
    {
        if (!released && Time.time >= releaseTime)
        {
            ReleaseBullet();
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (released) return;
        
        if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
            GameManager.Instance.EnemyKilled();
            ReleaseBullet();
        }
    }

    private void ReleaseBullet()
    {
        released = true;
        bulletPool.Release(this);
    }
}
