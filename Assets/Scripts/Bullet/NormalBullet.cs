using UnityEngine;
using Common;

namespace Bullet
{
    [RequireComponent(typeof(CircleCollider2D),typeof(Rigidbody2D))]
    public class NormalBullet : BulletBase
    {
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifetime = 5f; // 弾の寿命（秒）
        private Rigidbody2D rb;
        private float timer = 0f;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            // 前方に直進
            rb.linearVelocity = transform.up * speed;

            timer += Time.deltaTime;
            if (timer >= lifetime)
            {
                ReturnToPool();
                timer = 0f; // タイマーをリセット
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            IStatus status = collision.GetComponent<IStatus>();
            // 敵のレイヤーなどに当たったらプールに戻る
            if (CheckHit(status))
            {
                status.ApplyDamage(damageAmount);
                ReturnToPool();
            }
        }
    }
}
