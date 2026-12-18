using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    private void Update()
    {
        rb.linearVelocity = transform.up * 3;
    }
}
