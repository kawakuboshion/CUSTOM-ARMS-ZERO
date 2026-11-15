using Common;
using Enemy;
using Player;
using UnityEngine;

namespace Ability
{
    public class GravityWellField : MonoBehaviour
    {
        [Header("重力場のパラメータ")]
        [SerializeField] private float pullRadius = 8f;       // 引き寄せる範囲
        [SerializeField] private float pullForce = 12f;       // 引き寄せる強さ
        [SerializeField] private int damagePerTick = 5;       // 継続ダメージ量
        [SerializeField] private float tickInterval = 0.5f;   // ダメージを与える間隔（秒）
        [SerializeField] private float duration = 4f;         // 重力場の持続時間（秒）

        private IStatus ownerStatus;
        private float damageTimer;

        public void Initialize(GameObject owner, float? duration)
        {
            ownerStatus = owner.GetComponent<IStatus>();
            this.duration = duration ?? this.duration;
        }

        private void Start()
        {
            Destroy(gameObject, duration);
        }

        private void FixedUpdate()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pullRadius);
            damageTimer += Time.fixedDeltaTime;
            bool shouldDamage = damageTimer >= tickInterval;
            if (shouldDamage) damageTimer = 0f;

            foreach (var hit in hits)
            {
                if(ownerStatus.ActorType == ActorType.Player)
                {
                    AddGravityAndDamage<EnemyStatus>(shouldDamage, hit);
                }
                else
                {
                    AddGravityAndDamage<PlayerStatus>(shouldDamage, hit);
                }
            }
        }

        private void AddGravityAndDamage<T>(bool shouldDamage, Collider2D hit) where T : IStatus
        {
            if (hit.TryGetComponent<T>(out var target))
            {
                // 中心へ向かって敵を引き寄せる
                Vector2 direction = ((Vector2)transform.position - (Vector2)hit.transform.position).normalized;
                if (hit.TryGetComponent<Rigidbody2D>(out var rb))
                {
                    rb.AddForce(direction * pullForce);
                }
                else
                {
                    hit.transform.position += (Vector3)(direction * (pullForce * 0.5f) * Time.fixedDeltaTime);
                }

                // 一定間隔で継続ダメージを与える
                if (shouldDamage)
                {
                    target.ApplyDamage(damagePerTick);
                }
            }
        }
    }
}
