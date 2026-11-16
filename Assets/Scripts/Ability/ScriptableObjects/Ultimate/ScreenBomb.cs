using Bullet;
using Common;
using Enemy;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "ScreenBomb", menuName = "ScriptableObject/Ability/Ultimate/ScreenBomb")]
    public class ScreenBomb : AbilityData
    {
        [Header("ボム性能設定")]
        [SerializeField] private int bombDamage = 150;
        [SerializeField] private float bombRadius = 50f;

        public override void Execute(GameObject user)
        {
            if (!user.TryGetComponent(out IStatus userStatus)) return;

            SoundManager.Instance.PlaySE("Explosion");
            GameObject effectInstance = ObjectPool.Instance.Spawn(PoolObjectType.BossExplosion, user.transform.position, Quaternion.identity);

            Collider2D[] hits = Physics2D.OverlapCircleAll(user.transform.position, bombRadius);

            foreach (var hit in hits)
            {
                // 範囲内のすべての敵に大ダメージ
                if (hit.TryGetComponent<EnemyStatus>(out var enemy))
                {
                    enemy.ApplyDamage(bombDamage);
                }
                // 範囲内のすべての敵弾を消去
                else if (hit.TryGetComponent<BulletBase>(out var bullet) && bullet.CheckHit(userStatus, out _))
                {
                    bullet.ReturnToPool();
                }
            }
        }
    }
}
