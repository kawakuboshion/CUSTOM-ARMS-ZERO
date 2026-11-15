using Bullet;
using Common;
using UnityEngine;

namespace Ability
{
    public class SupportDrone : MonoBehaviour
    {
        [SerializeField] private float searchRadius = 20f;
        [SerializeField] private float rotateSpeed = 360f;

        private IStatus ownerStatus;
        private BulletBase bulletPrefab;
        private float fireInterval;
        private float fireTimer;
        private Transform target;

        public void Initialize(IStatus owner, BulletBase bullet, float interval, float duration)
        {
            ownerStatus = owner;
            bulletPrefab = bullet;
            fireInterval = interval;
            fireTimer = 0f;
            Destroy(gameObject, duration);
        }

        private void Update()
        {
            // タイムスロー中もプレイヤーの味方として通常速度で動くよう unscaledDeltaTime を使用
            float dt = Time.unscaledDeltaTime;

            UpdateTargetAndRotation(dt);

            fireTimer += dt;
            if (fireTimer >= fireInterval)
            {
                fireTimer = 0f;
                FireAtTarget();
            }
        }

        private void UpdateTargetAndRotation(float dt)
        {
            // ターゲットが未設定または撃破済みなら再検索
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                target = FindNearestEnemy();
            }

            if (target != null)
            {
                Vector2 dir = (target.position - transform.position).normalized;
                float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotateSpeed * dt);
            }
        }

        private void FireAtTarget()
        {
            if (bulletPrefab == null || ObjectPool.Instance == null) return;

            GameObject bulletObj = ObjectPool.Instance.Spawn(bulletPrefab.BulletType, transform.position, transform.rotation);
            if (bulletObj != null && bulletObj.TryGetComponent<BulletBase>(out var bullet))
            {
                bullet.Setup(ownerStatus.ActorType == ActorType.Player ? HitTarget.Enemy : HitTarget.Player);
            }
        }

        private Transform FindNearestEnemy()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRadius);
            Transform nearest = null;
            float minDistSqr = Mathf.Infinity;

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<IStatus>(out var status) && status.ActorType != ownerStatus.ActorType)
                {
                    float distSqr = (hit.transform.position - transform.position).sqrMagnitude;
                    if (distSqr < minDistSqr)
                    {
                        minDistSqr = distSqr;
                        nearest = hit.transform;
                    }
                }
            }
            return nearest;
        }
    }
}
