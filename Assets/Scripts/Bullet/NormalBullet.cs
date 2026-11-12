using UnityEngine;
using Common;

namespace Bullet
{
    [RequireComponent(typeof(CircleCollider2D),typeof(Rigidbody2D))]
    public class NormalBullet : BulletBase
    {
        private Rigidbody2D rb;
        private float timer = 0f;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            timer = 0f; // タイマーをリセット
        }

        private void FixedUpdate()
        {
            // 前方に直進
            rb.linearVelocity = transform.up * speed;

            timer += Time.deltaTime;
            if (timer >= lifeTime)
            {
                timer = 0f; // タイマーをリセット
                ReturnToPool();
            }
        }
    }
}
